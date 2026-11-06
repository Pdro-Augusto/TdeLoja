using SQLite;

namespace TdeLoja.Models;

public class Produto
{
    [PrimaryKey, AutoIncrement]
    public int CodigoProduto { get; set; }

    [MaxLength(50)]
    public string NomeProduto { get; set; } = "";

    [MaxLength(50)]
    public string Tipo { get; set; } = "";

    public decimal Preco { get; set; }
    public int QtdEstoque { get; set; }

    public override string ToString() =>
        $"{CodigoProduto} - {NomeProduto} ({Tipo}) - {Preco:C} | estoque: {QtdEstoque}";
}
