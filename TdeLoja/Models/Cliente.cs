using SQLite;

namespace TdeLoja.Models;

public class Cliente
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCliente { get; set; }

    [MaxLength(50)]
    public string Nome { get; set; } = "";

    public long RG { get; set; }              // INT(10): até 10 dígitos

    [MaxLength(14)]
    public string Telefone { get; set; } = "";

    public override string ToString() => $"{CodigoCliente} - {Nome} | RG {RG} | {Telefone}";
}
