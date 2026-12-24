using System.ComponentModel.DataAnnotations;

namespace ApiEjemplo.DTOs.Cliente
{
    public class ClienteCreateDTO
    {
        [Required]
        public int usuario_id { get; set; }

        public string? direccion { get; set; }
        public string? colonia { get; set; }
        public string? cp { get; set; }
        public string? estado_domicilio { get; set; }
        public string? municipio { get; set; }
        public DateTime? fecha_nacimiento { get; set; }
        public string? curp { get; set; }
        public string? rfc { get; set; }
    }
}