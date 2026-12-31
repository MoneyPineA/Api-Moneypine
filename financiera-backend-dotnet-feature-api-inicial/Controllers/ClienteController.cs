using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using ApiEjemplo.Data;
using ApiEjemplo.Models;
using ApiEjemplo.DTOs.Cliente;
using ApiEjemplo.Services;
using ApiEjemplo.Enums;
using ApiEjemplo.Helpers;

namespace ApiEjemplo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly ActivityService _activityService;

        public ClienteController(AppDbContext context, NotificationService notificationService, ActivityService activityService)
        {
            _context = context;
            _notificationService = notificationService;
            _activityService = activityService;
        }

        // ============================
        // GET: api/Cliente
        // Obtiene TODOS los clientes
        // ============================
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var clientes = await _context.Clientes
                .Include(c => c.Usuario)
                .Select(c => new ClienteDTO
                {
                    cliente_id         = c.cliente_id,
                    clave_cliente      = c.clave_cliente ?? $"MP-{c.cliente_id.ToString().PadLeft(5, '0')}",
                    usuario_id         = c.usuario_id,
                    tipo_cliente       = c.tipo_cliente,
                    ruta_vinculacion   = c.ruta_vinculacion,
                    permitir_acceso_web= c.permitir_acceso_web,
                    nombre_usuario     = c.Usuario != null ? c.Usuario.nombre    : null,
                    apellido_usuario   = c.Usuario != null ? c.Usuario.apellido  : null,
                    apellido_materno   = c.apellido_materno,
                    apellido_paterno   = c.apellido_paterno,  // MONEYPINE-FIX: campo separado para Excel del Buró
                    correo_usuario     = c.Usuario != null ? c.Usuario.correo    : null,
                    telefono_usuario   = c.Usuario != null ? c.Usuario.telefono  : null,
                    estado_usuario     = c.Usuario != null ? c.Usuario.estado.ToString() : null, // MONEYPINE-FIX: exponer estado del usuario
                    sexo               = c.sexo,
                    estado_civil       = c.estado_civil,
                    lugar_nacimiento   = c.lugar_nacimiento,
                    no_dependientes    = c.no_dependientes,
                    telefono_oficina   = c.telefono_oficina,
                    telefono_particular= c.telefono_particular,
                    direccion          = c.direccion,
                    colonia            = c.colonia,
                    cp               = c.cp,               // MONEYPINE-FIX: exponer cp para Excel del Buró
                    municipio        = c.municipio,        // MONEYPINE-FIX: exponer municipio
                    ciudad           = c.ciudad,           // MONEYPINE-FIX: exponer ciudad
                    estado_domicilio = c.estado_domicilio, // MONEYPINE-FIX: exponer estado_domicilio
                    num_ext          = c.num_ext,
                    calle            = c.calle,
                    numero_int       = c.numero_int,
                    ref_calle1       = c.ref_calle1,
                    ref_calle2       = c.ref_calle2,
                    ref_adicional    = c.ref_adicional,
                    tel_celular      = c.tel_celular,
                    fec_alta         = c.fec_alta,
                    fec_baja         = c.fec_baja,
                    latitud          = c.latitud,
                    longitud         = c.longitud,
                    fecha_nacimiento   = c.fecha_nacimiento,
                    curp               = c.curp,
                    rfc                = c.rfc,
                    empresa_nombre     = c.empresa_nombre,
                    empresa_rfc        = c.empresa_rfc,
                    empresa_correo     = c.empresa_correo,
                    empresa_telefono_oficina    = c.empresa_telefono_oficina,
                    empresa_telefono_particular = c.empresa_telefono_particular,
                    empresa_telefono_celular    = c.empresa_telefono_celular,
                })
                .ToListAsync();

            return Ok(clientes);
        }

        // ============================
        // GET: api/Cliente/5
        // Obtiene un cliente por ID
        // ============================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // MONEYPINE-FIX: la entidad cruda no serializa Usuario ([JsonIgnore]),
            // por lo que nombre/apellido/correo/telefono nunca llegaban al frontend.
            // Se responde con el mismo DTO plano que el listado.
            var cliente = await _context.Clientes
                .Include(c => c.Usuario)
                .Where(c => c.cliente_id == id)
                .Select(c => new ClienteDTO
                {
                    cliente_id         = c.cliente_id,
                    clave_cliente      = c.clave_cliente ?? $"MP-{c.cliente_id.ToString().PadLeft(5, '0')}",
                    usuario_id         = c.usuario_id,
                    tipo_cliente       = c.tipo_cliente,
                    ruta_vinculacion   = c.ruta_vinculacion,
                    permitir_acceso_web= c.permitir_acceso_web,
                    nombre_usuario     = c.Usuario != null ? c.Usuario.nombre    : null,
                    apellido_usuario   = c.Usuario != null ? c.Usuario.apellido  : null,
                    apellido_materno   = c.apellido_materno,
                    apellido_paterno   = c.apellido_paterno,
                    correo_usuario     = c.Usuario != null ? c.Usuario.correo    : null,
                    telefono_usuario   = c.Usuario != null ? c.Usuario.telefono  : null,
                    estado_usuario     = c.Usuario != null ? c.Usuario.estado.ToString() : null,
                    sexo               = c.sexo,
                    estado_civil       = c.estado_civil,
                    lugar_nacimiento   = c.lugar_nacimiento,
                    no_dependientes    = c.no_dependientes,
                    telefono_oficina   = c.telefono_oficina,
                    telefono_particular= c.telefono_particular,
                    direccion          = c.direccion,
                    colonia            = c.colonia,
                    cp                 = c.cp,
                    municipio          = c.municipio,
                    ciudad             = c.ciudad,
                    estado_domicilio   = c.estado_domicilio,
                    num_ext            = c.num_ext,
                    calle              = c.calle,
                    numero_int         = c.numero_int,
                    ref_calle1         = c.ref_calle1,
                    ref_calle2         = c.ref_calle2,
                    ref_adicional      = c.ref_adicional,
                    tel_celular        = c.tel_celular,
                    fec_alta           = c.fec_alta,
                    fec_baja           = c.fec_baja,
                    latitud            = c.latitud,
                    longitud           = c.longitud,
                    fecha_nacimiento   = c.fecha_nacimiento,
                    curp               = c.curp,
                    rfc                = c.rfc,
                    empresa_nombre     = c.empresa_nombre,
                    empresa_rfc        = c.empresa_rfc,
                    empresa_correo     = c.empresa_correo,
                    empresa_telefono_oficina    = c.empresa_telefono_oficina,
                    empresa_telefono_particular = c.empresa_telefono_particular,
                    empresa_telefono_celular    = c.empresa_telefono_celular,
                })
                .FirstOrDefaultAsync();

            if (cliente == null)
                return NotFound("Cliente no encontrado");

            return Ok(cliente);
        }

        // ============================
        // POST: api/Cliente
        // Crea un nuevo cliente
        // ============================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteCreateDTO dto)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.usuario_id == dto.usuario_id);

            if (usuario == null)
                return BadRequest("El usuario asociado no existe");

            // Reintento tras perder la respuesta: el cliente ya se había guardado, no duplicarlo
            var yaGuardado = await _context.Clientes
                .Where(c => c.usuario_id == dto.usuario_id)
                .Select(c => (int?)c.cliente_id)
                .FirstOrDefaultAsync();
            if (yaGuardado != null)
                return Conflict(new { message = $"Este cliente ya quedó registrado con el número {yaGuardado}. Búscalo en Consultar cliente." });

            // MONEYPINE-FIX: el alta guardaba solo unos cuantos campos y el resto
            // había que volver a capturarlo editando el cliente (PUT)
            var cliente = new Cliente
            {
                usuario_id = dto.usuario_id,
                tipo_cliente = ValoresClienteHelper.TipoCliente(dto.tipo_cliente),
                ruta_vinculacion = dto.ruta_vinculacion,
                permitir_acceso_web = dto.permitir_acceso_web ?? false,

                apellido_materno = dto.apellido_materno,
                // La pantalla anterior solo lo mandaba en el usuario; "-" es su relleno para vacío
                apellido_paterno = dto.apellido_paterno ?? (usuario.apellido == "-" ? null : usuario.apellido),
                sexo = ValoresClienteHelper.Sexo(dto.sexo),
                estado_civil = ValoresClienteHelper.EstadoCivil(dto.estado_civil),
                lugar_nacimiento = dto.lugar_nacimiento,
                no_dependientes = dto.no_dependientes,
                telefono_oficina = dto.telefono_oficina,
                telefono_particular = dto.telefono_particular,
                tel_celular = dto.tel_celular,

                direccion = dto.direccion,
                colonia = dto.colonia,
                cp = dto.cp,
                estado_domicilio = dto.estado_domicilio,
                municipio = dto.municipio,
                ciudad = dto.ciudad,
                calle = dto.calle,
                num_ext = dto.num_ext,
                numero_int = dto.numero_int,
                ref_calle1 = dto.ref_calle1,
                ref_calle2 = dto.ref_calle2,
                ref_adicional = dto.ref_adicional,
                latitud = dto.latitud,
                longitud = dto.longitud,

                fecha_nacimiento = dto.fecha_nacimiento,
                curp = dto.curp,
                rfc = dto.rfc,

                empresa_nombre = dto.empresa_nombre,
                empresa_rfc = dto.empresa_rfc,
                empresa_correo = dto.empresa_correo,
                empresa_telefono_oficina = dto.empresa_telefono_oficina,
                empresa_telefono_particular = dto.empresa_telefono_particular,
                empresa_telefono_celular = dto.empresa_telefono_celular,

                fec_alta = TimeHelper.GetMexicoTime(),
            };

            _context.Clientes.Add(cliente);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DatoDemasiadoLargo(ex) is string mensaje)
            {
                return BadRequest(new { message = mensaje });
            }

            cliente.clave_cliente = $"MP-{cliente.cliente_id.ToString().PadLeft(5, '0')}";
            await _context.SaveChangesAsync();

            var nombre = $"{usuario.nombre} {usuario.apellido}";

            await _notificationService.CreateNotification(
                1,
                $"Nuevo cliente registrado: {nombre}",
                NotificationLevel.POSITIVE
            );
            await _activityService.CreateActivity(
                ActivityType.CUSTOM,
                cliente.cliente_id,
                0,
                NotificationLevel.POSITIVE
            );

            return Ok(cliente);
        }

        // ============================
        // PUT: api/Cliente/5
        // Actualiza un cliente existente
        // ============================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDTO dto)
        {
            if (id != dto.cliente_id)
                return BadRequest("El ID no coincide");

            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound("Cliente no encontrado");

            var paternoAntes = cliente.apellido_paterno;
            var maternoAntes = cliente.apellido_materno;

            cliente.usuario_id = dto.usuario_id;
            cliente.tipo_cliente = ValoresClienteHelper.TipoCliente(dto.tipo_cliente) ?? cliente.tipo_cliente;
            cliente.ruta_vinculacion = dto.ruta_vinculacion ?? cliente.ruta_vinculacion;
            if (dto.permitir_acceso_web.HasValue)
                cliente.permitir_acceso_web = dto.permitir_acceso_web.Value;

            cliente.apellido_materno = dto.apellido_materno ?? cliente.apellido_materno;
            cliente.apellido_paterno = dto.apellido_paterno ?? cliente.apellido_paterno;
            cliente.sexo = ValoresClienteHelper.Sexo(dto.sexo) ?? cliente.sexo;
            cliente.estado_civil = ValoresClienteHelper.EstadoCivil(dto.estado_civil) ?? cliente.estado_civil;
            cliente.lugar_nacimiento = dto.lugar_nacimiento ?? cliente.lugar_nacimiento;
            if (dto.no_dependientes.HasValue)
                cliente.no_dependientes = dto.no_dependientes;
            cliente.telefono_oficina = dto.telefono_oficina ?? cliente.telefono_oficina;
            cliente.telefono_particular = dto.telefono_particular ?? cliente.telefono_particular;

            cliente.direccion        = dto.direccion        ?? cliente.direccion;
            cliente.colonia          = dto.colonia          ?? cliente.colonia;
            cliente.cp               = dto.cp               ?? cliente.cp;
            cliente.estado_domicilio = dto.estado_domicilio ?? cliente.estado_domicilio;
            cliente.municipio        = dto.municipio        ?? cliente.municipio;
            cliente.num_ext          = dto.num_ext          ?? cliente.num_ext;
            cliente.ciudad           = dto.ciudad           ?? cliente.ciudad;
            cliente.calle            = dto.calle            ?? cliente.calle;
            cliente.numero_int       = dto.numero_int       ?? cliente.numero_int;
            cliente.ref_calle1       = dto.ref_calle1       ?? cliente.ref_calle1;
            cliente.ref_calle2       = dto.ref_calle2       ?? cliente.ref_calle2;
            cliente.ref_adicional    = dto.ref_adicional    ?? cliente.ref_adicional;
            cliente.tel_celular      = dto.tel_celular      ?? cliente.tel_celular;
            cliente.latitud          = dto.latitud          ?? cliente.latitud;
            cliente.longitud         = dto.longitud         ?? cliente.longitud;
            cliente.fecha_nacimiento = dto.fecha_nacimiento ?? cliente.fecha_nacimiento;
            cliente.curp = dto.curp ?? cliente.curp;
            cliente.rfc = dto.rfc ?? cliente.rfc;

            cliente.empresa_nombre = dto.empresa_nombre ?? cliente.empresa_nombre;
            cliente.empresa_rfc = dto.empresa_rfc ?? cliente.empresa_rfc;
            cliente.empresa_correo = dto.empresa_correo ?? cliente.empresa_correo;
            cliente.empresa_telefono_oficina = dto.empresa_telefono_oficina ?? cliente.empresa_telefono_oficina;
            cliente.empresa_telefono_particular = dto.empresa_telefono_particular ?? cliente.empresa_telefono_particular;
            cliente.empresa_telefono_celular = dto.empresa_telefono_celular ?? cliente.empresa_telefono_celular;

            // Actualizar datos del usuario asociado
            if (dto.nombre != null || dto.apellido != null || dto.correo != null || dto.telefono != null
                || dto.apellido_paterno != null || dto.apellido_materno != null)
            {
                var usuario = await _context.Usuarios.FindAsync(cliente.usuario_id);
                if (usuario != null)
                {
                    if (dto.nombre != null) usuario.nombre = dto.nombre;
                    usuario.apellido = dto.apellido ?? NombreHelper.SincronizarApellido(
                        usuario.apellido, paternoAntes, maternoAntes,
                        cliente.apellido_paterno, cliente.apellido_materno);
                    if (dto.correo != null) usuario.correo = dto.correo;
                    if (dto.telefono != null) usuario.telefono = dto.telefono;
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DatoDemasiadoLargo(ex) is string mensaje)
            {
                return BadRequest(new { message = mensaje });
            }

            return NoContent();
        }

        // MONEYPINE-FIX: varias columnas de cliente vienen del sistema anterior con tamaño
        // limitado. Si un texto no cabe, MySQL rechaza todo el guardado y en producción solo
        // se veía "Ocurrió un error inesperado": se dice cuál dato hay que acortar.
        private static readonly Dictionary<string, string> EtiquetasCliente = new()
        {
            ["apellido_paterno"] = "Apellido paterno",
            ["tel_celular"]      = "Teléfono celular",
            ["calle"]            = "Calle",
            ["numero_int"]       = "Número interior",
            ["ref_calle1"]       = "Entre calles (primera)",
            ["ref_calle2"]       = "Entre calles (segunda)",
            ["ref_adicional"]    = "Referencia de ubicación / adicional",
        };

        private static string? DatoDemasiadoLargo(DbUpdateException ex)
        {
            if (ex.InnerException is not MySqlException { ErrorCode: MySqlErrorCode.DataTooLong } my)
                return null;

            // "Data too long for column 'ref_calle1' at row 1"
            var columna = my.Message.Split('\'').ElementAtOrDefault(1) ?? "";
            return $"El dato \"{EtiquetasCliente.GetValueOrDefault(columna, columna)}\" es demasiado largo. Acórtalo e intenta de nuevo.";
        }

        // ============================
        // POST: api/Cliente/backfill-claves
        // Genera claves MP-XXXXX para clientes que no la tengan
        // ============================
        [HttpPost("backfill-claves")]
        public async Task<IActionResult> BackfillClaves()
        {
            var sinClave = await _context.Clientes
                .Where(c => c.clave_cliente == null || c.clave_cliente == "")
                .ToListAsync();

            foreach (var c in sinClave)
                c.clave_cliente = $"MP-{c.cliente_id.ToString().PadLeft(5, '0')}";

            await _context.SaveChangesAsync();
            return Ok(new { actualizados = sinClave.Count });
        }

        // ============================
        // DELETE: api/Cliente/5
        // Elimina un cliente — SOLO ADMIN.
        // La regla de negocio se valida aquí (no en el frontend):
        // un cliente con créditos ACTIVO o ATRASADO no puede eliminarse.
        // ============================
        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound("Cliente no encontrado");

            var creditosActivos = await _context.Prestamos
                .CountAsync(p => p.cliente_id == id &&
                    (p.estatus == EstatusPrestamo.ACTIVO || p.estatus == EstatusPrestamo.ATRASADO));

            if (creditosActivos > 0)
                return Conflict(new
                {
                    message = $"No se puede eliminar: el cliente tiene {creditosActivos} crédito(s) activo(s) o atrasado(s).",
                    creditos_activos = creditosActivos,
                });

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            await _notificationService.CreateNotification(
                1,
                $"Cliente #{id} eliminado del sistema",
                NotificationLevel.NEUTRAL
            );

            return NoContent();
        }

        // ============================
        // GET: api/Cliente/{id}/anotaciones
        // Lista las anotaciones del cliente con el nombre del autor
        // ============================
        [Authorize]
        [HttpGet("{id}/anotaciones")]
        public async Task<IActionResult> GetAnotaciones(int id)
        {
            var existe = await _context.Clientes.AnyAsync(c => c.cliente_id == id);
            if (!existe)
                return NotFound("Cliente no encontrado");

            var anotaciones = await _context.ClienteAnotaciones
                .Where(a => a.cliente_id == id)
                .OrderByDescending(a => a.fecha_creacion)
                .Select(a => new
                {
                    a.anotacion_id,
                    a.cliente_id,
                    a.origen,
                    a.anotacion,
                    a.fecha_creacion,
                    autor = a.Usuario != null ? $"{a.Usuario.nombre} {a.Usuario.apellido}".Trim() : null,
                })
                .ToListAsync();

            return Ok(anotaciones);
        }

        // ============================
        // POST: api/Cliente/{id}/anotaciones
        // Crea una anotación; el autor se toma del JWT
        // ============================
        [Authorize]
        [HttpPost("{id}/anotaciones")]
        public async Task<IActionResult> CreateAnotacion(int id, [FromBody] AnotacionCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.anotacion))
                return BadRequest("La anotación no puede estar vacía");

            var existe = await _context.Clientes.AnyAsync(c => c.cliente_id == id);
            if (!existe)
                return NotFound("Cliente no encontrado");

            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var usuarioId))
                return Unauthorized("Token sin identificador de usuario");

            var nueva = new ClienteAnotacion
            {
                cliente_id = id,
                usuario_id = usuarioId,
                origen     = string.IsNullOrWhiteSpace(dto.origen) ? "MANUAL" : dto.origen!.Trim().ToUpper(),
                anotacion  = dto.anotacion.Trim(),
            };

            _context.ClienteAnotaciones.Add(nueva);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAnotaciones), new { id }, new
            {
                nueva.anotacion_id,
                nueva.cliente_id,
                nueva.origen,
                nueva.anotacion,
                nueva.fecha_creacion,
            });
        }

        // ============================
        // DELETE: api/Cliente/anotaciones/{anotacionId}
        // Solo ADMIN puede eliminar anotaciones
        // ============================
        [Authorize(Roles = "ADMIN")]
        [HttpDelete("anotaciones/{anotacionId}")]
        public async Task<IActionResult> DeleteAnotacion(int anotacionId)
        {
            var anotacion = await _context.ClienteAnotaciones.FindAsync(anotacionId);
            if (anotacion == null)
                return NotFound("Anotación no encontrada");

            _context.ClienteAnotaciones.Remove(anotacion);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ============================
        // GET: api/Cliente/{id}/referencias
        // Referencias personales del cliente
        // ============================
        [HttpGet("{id}/referencias")]
        public async Task<IActionResult> GetReferencias(int id)
        {
            var existe = await _context.Clientes.AnyAsync(c => c.cliente_id == id);
            if (!existe)
                return NotFound("Cliente no encontrado");

            var referencias = await _context.ClienteReferencias
                .Where(r => r.cliente_id == id)
                .OrderBy(r => r.referencia_id)
                .Select(r => new { r.referencia_id, r.nombre, r.telefono, r.domicilio })
                .ToListAsync();

            return Ok(referencias);
        }

        // ============================
        // PUT: api/Cliente/{id}/referencias
        // Reemplaza las referencias del cliente: el alta y la edición mandan
        // siempre la lista completa. Las filas vacías se ignoran.
        // ============================
        private const int MaxReferencias = 3;

        [HttpPut("{id}/referencias")]
        public async Task<IActionResult> GuardarReferencias(int id, [FromBody] List<ReferenciaDTO> dto)
        {
            var existe = await _context.Clientes.AnyAsync(c => c.cliente_id == id);
            if (!existe)
                return NotFound("Cliente no encontrado");

            static string? Limpio(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

            var nuevas = dto
                .Select(r => new { nombre = Limpio(r.nombre), telefono = Limpio(r.telefono), domicilio = Limpio(r.domicilio) })
                .Where(r => r.nombre != null || r.telefono != null || r.domicilio != null)
                .ToList();

            if (nuevas.Count > MaxReferencias)
                return BadRequest($"Se permiten máximo {MaxReferencias} referencias");
            if (nuevas.Any(r => r.nombre == null))
                return BadRequest("Cada referencia necesita un nombre");

            var actuales = await _context.ClienteReferencias.Where(r => r.cliente_id == id).ToListAsync();
            _context.ClienteReferencias.RemoveRange(actuales);
            _context.ClienteReferencias.AddRange(nuevas.Select(r => new ClienteReferencia
            {
                cliente_id = id,
                nombre     = r.nombre!,
                telefono   = r.telefono,
                domicilio  = r.domicilio,
            }));
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class AnotacionCreateDTO
    {
        public string anotacion { get; set; } = string.Empty;
        public string? origen { get; set; }
    }

    public class ReferenciaDTO
    {
        [MaxLength(150)]
        public string? nombre { get; set; }

        [MaxLength(30)]
        public string? telefono { get; set; }

        [MaxLength(300)]
        public string? domicilio { get; set; }
    }
}