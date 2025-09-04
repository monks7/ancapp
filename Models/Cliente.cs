using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace AncestralApp.Models;

[Table("Cliente")]
public class Cliente : BaseModel
{
    [PrimaryKey("id", false)]
    public long Id { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("nombre_cliente")]
    public string? NombreCliente { get; set; }

    [Column("tipo_cliente")]
    public string? TipoCliente { get; set; }

    [Column("responsable")]
    public string? Responsable { get; set; }

    [Column("aniversario")]
    public DateTime? Aniversario { get; set; }

    [Column("ref_cliente")]
    public long? RefCliente { get; set; }

    [Column("tipo_precio")]
    public short? TipoPrecio { get; set; }

    [Column("saldo_cliente")]
    public decimal SaldoCliente { get; set; }

    [Column("barril_cliente")]
    public int BarrilCliente { get; set; }

    [Column("co2_cliente")]
    public int? Co2Cliente { get; set; }

    [Column("nota_cliente")]
    public string? NotaCliente { get; set; }

    [Column("active")]
    public bool Active { get; set; }

    [Column("id_external")]
    public string IdExternal { get; set; } = string.Empty;
}
