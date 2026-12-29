using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ApiEjemplo.Helpers;
using ApiEjemplo.Tenancy;

namespace ApiEjemplo.Models
{
    // MONEYPINE-FIX: referencias personales del cliente ("Datos de contacto de
    // referencia" del alta). Antes se capturaban pero no había dónde guardarlas.
    [Table("cliente_referencia")]
    public class ClienteReferencia : ITenantEntity
    {
        [Key]
        public int referencia_id { get; set; }

        public int prestamista_id { get; set; }

        [Required]
        public int cliente_id { get; set; }

        [Required]
        [MaxLength(150)]
        public string nombre { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? telefono { get; set; }

        [MaxLength(300)]
        public string? domicilio { get; set; }

        public DateTime fecha_creacion { get; set; } = TimeHelper.GetMexicoTime();

        [JsonIgnore]
        public Cliente? Cliente { get; set; }
    }
}
