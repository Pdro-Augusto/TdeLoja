using System.Text.RegularExpressions;
using TdeLoja.Data;
using TdeLoja.Models;

namespace TdeLoja.Services;

public class ClienteService(DatabaseContext ctx)
{
    public async Task<List<Cliente>> ListarAsync()
    {
        var db = await ctx.GetAsync();
        return await db.Table<Cliente>().OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<Cliente?> ObterAsync(int codigo)
    {
        var db = await ctx.GetAsync();
        return await db.FindAsync<Cliente>(codigo);
    }

    public async Task SalvarAsync(Cliente c)
    {
        Validar(c);
        var db = await ctx.GetAsync();
        if (c.CodigoCliente == 0) await db.InsertAsync(c);
        else await db.UpdateAsync(c);
    }

    public async Task ExcluirAsync(int codigo)
    {
        var db = await ctx.GetAsync();
        var compras = await db.Table<Compra>().Where(x => x.CodigoCliente == codigo).CountAsync();
        if (compras > 0)
            throw new ValidationException($"Não é possível excluir: o cliente possui {compras} compra(s) registrada(s).");
        await db.DeleteAsync<Cliente>(codigo);
    }

    private static void Validar(Cliente c)
    {
        if (string.IsNullOrWhiteSpace(c.Nome))
            throw new ValidationException("O nome é obrigatório.");
        if (c.Nome.Length > 50)
            throw new ValidationException("O nome deve ter no máximo 50 caracteres.");
        if (c.RG <= 0 || c.RG > 9_999_999_999)
            throw new ValidationException("O RG deve ser um número positivo de até 10 dígitos.");
        if (string.IsNullOrWhiteSpace(c.Telefone))
            throw new ValidationException("O telefone é obrigatório.");
        if (c.Telefone.Length > 14 || !Regex.IsMatch(c.Telefone, @"^[\d\s()+-]{8,14}$"))
            throw new ValidationException("Telefone inválido (8 a 14 caracteres: dígitos, espaços, parênteses, + ou -).");
    }
}
