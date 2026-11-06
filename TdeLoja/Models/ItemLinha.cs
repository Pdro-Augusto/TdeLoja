namespace TdeLoja.Models;

/// <summary>Item em edição na tela de compra (ainda não persistido).</summary>
public class ItemLinha
{
    public int CodigoProduto { get; set; }
    public string NomeProduto { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal ValorParcial { get; set; }
    public string Descricao => $"{NomeProduto} x {Quantidade} = {ValorParcial:C}";
}
