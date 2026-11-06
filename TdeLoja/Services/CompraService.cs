using TdeLoja.Data;
using TdeLoja.Models;

namespace TdeLoja.Services;

/// <summary>
/// CRUD de Compra e ItemCompra. Os itens são gravados junto com a compra, em transação,
/// com cálculo de ValorParcial/ValorTotal e controle de estoque.
/// </summary>
public class CompraService(DatabaseContext ctx)
{
    public async Task<List<Compra>> ListarAsync()
    {
        var db = await ctx.GetAsync();
        return await db.Table<Compra>().OrderByDescending(c => c.DataCompra).ToListAsync();
    }

    public async Task<List<ItemCompra>> ListarItensAsync(int codigoCompra)
    {
        var db = await ctx.GetAsync();
        return await db.Table<ItemCompra>().Where(i => i.CodigoCompra == codigoCompra).ToListAsync();
    }

    public async Task SalvarAsync(Compra compra, List<ItemCompra> itens)
    {
        var db = await ctx.GetAsync();

        // ---- validações ----
        if (compra.CodigoCliente <= 0 || await db.FindAsync<Cliente>(compra.CodigoCliente) == null)
            throw new ValidationException("Selecione um cliente válido.");
        if (compra.DataCompra.Date > DateTime.Today)
            throw new ValidationException("A data da compra não pode ser futura.");
        if (itens.Count == 0)
            throw new ValidationException("Adicione ao menos um item à compra.");
        if (itens.Any(i => i.Quantidade <= 0))
            throw new ValidationException("A quantidade de cada item deve ser maior que zero.");
        if (itens.GroupBy(i => i.CodigoProduto).Any(g => g.Count() > 1))
            throw new ValidationException("Há produtos repetidos na compra.");

        var antigos = compra.CodigoCompra == 0
            ? new List<ItemCompra>()
            : await ListarItensAsync(compra.CodigoCompra);

        var produtos = new Dictionary<int, Produto>();
        foreach (var item in itens)
        {
            var p = await db.FindAsync<Produto>(item.CodigoProduto)
                    ?? throw new ValidationException($"Produto {item.CodigoProduto} não encontrado.");

            // ao editar, a quantidade antiga volta ao estoque disponível
            var devolvido = antigos.Where(a => a.CodigoProduto == item.CodigoProduto).Sum(a => a.Quantidade);
            var disponivel = p.QtdEstoque + devolvido;
            if (item.Quantidade > disponivel)
                throw new ValidationException($"Estoque insuficiente de '{p.NomeProduto}' (disponível: {disponivel}).");

            item.ValorParcial = p.Preco * item.Quantidade;
            produtos[p.CodigoProduto] = p;
        }

        // produtos de itens removidos na edição também precisam receber o estoque de volta
        foreach (var a in antigos.Where(a => !produtos.ContainsKey(a.CodigoProduto)))
        {
            var p = await db.FindAsync<Produto>(a.CodigoProduto);
            if (p != null) produtos[p.CodigoProduto] = p;
        }

        compra.ValorTotal = itens.Sum(i => i.ValorParcial);

        // ---- gravação atômica ----
        await db.RunInTransactionAsync(tx =>
        {
            foreach (var a in antigos)
            {
                if (produtos.TryGetValue(a.CodigoProduto, out var p)) p.QtdEstoque += a.Quantidade;
                tx.Delete(a);
            }
            foreach (var i in itens)
                produtos[i.CodigoProduto].QtdEstoque -= i.Quantidade;

            if (compra.CodigoCompra == 0) tx.Insert(compra);
            else tx.Update(compra);

            foreach (var i in itens)
            {
                i.CodigoItem = 0;
                i.CodigoCompra = compra.CodigoCompra;
                tx.Insert(i);
            }
            foreach (var p in produtos.Values) tx.Update(p);
        });
    }

    public async Task ExcluirAsync(int codigoCompra)
    {
        var db = await ctx.GetAsync();
        if (await db.FindAsync<Compra>(codigoCompra) == null)
            throw new ValidationException("Compra não encontrada.");

        var itens = await ListarItensAsync(codigoCompra);
        await db.RunInTransactionAsync(tx =>
        {
            foreach (var i in itens)
            {
                var p = tx.Find<Produto>(i.CodigoProduto);
                if (p != null) { p.QtdEstoque += i.Quantidade; tx.Update(p); }
                tx.Delete(i);
            }
            tx.Delete<Compra>(codigoCompra);
        });
    }
}
