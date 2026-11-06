using TdeLoja.Data;
using TdeLoja.Models;

namespace TdeLoja.Services;

public class ProdutoService(DatabaseContext ctx)
{
    public async Task<List<Produto>> ListarAsync()
    {
        var db = await ctx.GetAsync();
        return await db.Table<Produto>().OrderBy(p => p.NomeProduto).ToListAsync();
    }

    public async Task<Produto?> ObterAsync(int codigo)
    {
        var db = await ctx.GetAsync();
        return await db.FindAsync<Produto>(codigo);
    }

    public async Task SalvarAsync(Produto p)
    {
        Validar(p);
        var db = await ctx.GetAsync();
        if (p.CodigoProduto == 0) await db.InsertAsync(p);
        else await db.UpdateAsync(p);
    }

    public async Task ExcluirAsync(int codigo)
    {
        var db = await ctx.GetAsync();
        var usos = await db.Table<ItemCompra>().Where(i => i.CodigoProduto == codigo).CountAsync();
        if (usos > 0)
            throw new ValidationException("Não é possível excluir: o produto já foi vendido em alguma compra.");
        await db.DeleteAsync<Produto>(codigo);
    }

    private static void Validar(Produto p)
    {
        if (string.IsNullOrWhiteSpace(p.NomeProduto))
            throw new ValidationException("O nome do produto é obrigatório.");
        if (p.NomeProduto.Length > 50)
            throw new ValidationException("O nome do produto deve ter no máximo 50 caracteres.");
        if (string.IsNullOrWhiteSpace(p.Tipo))
            throw new ValidationException("O tipo é obrigatório.");
        if (p.Tipo.Length > 50)
            throw new ValidationException("O tipo deve ter no máximo 50 caracteres.");
        if (p.Preco <= 0)
            throw new ValidationException("O preço deve ser maior que zero.");
        if (p.QtdEstoque < 0)
            throw new ValidationException("A quantidade em estoque não pode ser negativa.");
    }
}
