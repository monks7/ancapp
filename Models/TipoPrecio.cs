using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace AncestralApp.Models;

[Table("Tipo_Precio")]
public class TipoPrecio : BaseModel
{
    [PrimaryKey("id_tipo_precio", false)]
    public short IdTipoPrecio { get; set; }

    [Column("nombre_tipo_precio")] public string? Nombre { get; set; }
    [Column("desc_tipo_precio")] public string? Descripcion { get; set; }

    [Column("active")] public bool? Activo { get; set; }
}
