using System.ComponentModel.DataAnnotations;

namespace PodoFlowFront.Models;

public class Paciente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de documento.")]
    public string TipoDocumento { get; set; } = "Cédula";

    [Required(ErrorMessage = "Ingrese el número de identificación.")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los nombres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los apellidos.")]
    public string Apellidos { get; set; } = string.Empty;

    public DateTime? FechaNacimiento { get; set; }

    public string Genero { get; set; } = "No especificado";

    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la dirección.")]
    public string Direccion { get; set; } = string.Empty;

    public string Antecedentes { get; set; } = string.Empty;
    public bool ConsentimientoAtencion { get; set; }
    public bool ConsentimientoRecordatorios { get; set; }
    public bool ConsentimientoAnaliticaSeudonimizada { get; set; }
    public string Estado { get; set; } = "Activo";

    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    public Paciente Clone()
    {
        return (Paciente)MemberwiseClone();
    }
}

public class Cita
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un paciente.")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "Seleccione la fecha.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Ingrese la hora.")]
    public string Hora { get; set; } = "09:00";

    [Required(ErrorMessage = "Seleccione la modalidad.")]
    public string Modalidad { get; set; } = "Consultorio";

    [Required(ErrorMessage = "Seleccione el servicio.")]
    public string Servicio { get; set; } = "Quiropodia";

    public string Estado { get; set; } = "Solicitada";
    public string DireccionAtencion { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string Responsable { get; set; } = "Podóloga / Administradora";

    public string FechaTexto => $"{Fecha:dd/MM/yyyy} {Hora}";

    public Cita Clone()
    {
        return (Cita)MemberwiseClone();
    }
}

public class IngresoClinico
{
    public int Id { get; set; }
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "Ingrese la fecha de atención.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Ingrese el motivo de consulta.")]
    public string MotivoConsulta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese lo realizado en consulta.")]
    public string ProcedimientoRealizado { get; set; } = string.Empty;

    public string DiagnosticoReferencial { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;

    public List<UsoInsumo> InsumosUsados { get; set; } = new();
    public List<string> Imagenes { get; set; } = new();
}

public class UsoInsumo
{
    public int InsumoId { get; set; }
    public string InsumoNombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = string.Empty;
}

public class Insumo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre del insumo.")]
    public string Nombre { get; set; } = string.Empty;

    public string Categoria { get; set; } = "Insumo médico";

    [Range(0, 999999, ErrorMessage = "El stock no puede ser negativo.")]
    public decimal StockActual { get; set; }

    [Range(0, 999999, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public decimal StockMinimo { get; set; }

    public string Unidad { get; set; } = "unidad";
    public DateTime? FechaVencimiento { get; set; }
    public string Estado => StockActual <= StockMinimo ? "Stock bajo" : "Disponible";

    public Insumo Clone()
    {
        return (Insumo)MemberwiseClone();
    }
}

public class Pago
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un paciente.")]
    public int PacienteId { get; set; }

    public int? CitaId { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Ingrese el servicio.")]
    public string Servicio { get; set; } = string.Empty;

    [Range(0.01, 999999, ErrorMessage = "Ingrese un valor válido.")]
    public decimal Valor { get; set; }

    public string Metodo { get; set; } = "Efectivo";
    public string Estado { get; set; } = "Pagado";
    public string Referencia { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
}

public class Auditoria
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Usuario { get; set; } = "admin@todopie.ec";
    public string Modulo { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string Resultado { get; set; } = "Correcto";
    public string Ip { get; set; } = "127.0.0.1";
    public string Detalle { get; set; } = string.Empty;
}

public class SolicitudDerecho
{
    public int Id { get; set; }
    public int? PacienteId { get; set; }

    [Required(ErrorMessage = "Seleccione el derecho solicitado.")]
    public string TipoDerecho { get; set; } = "Acceso";

    public DateTime FechaRecepcion { get; set; } = DateTime.Today;
    public string Estado { get; set; } = "Recibida";

    [Required(ErrorMessage = "Ingrese la descripción de la solicitud.")]
    public string Descripcion { get; set; } = string.Empty;

    public string ResponsableAtencion { get; set; } = "Podóloga / Administradora";
    public string RespuestaEmitida { get; set; } = string.Empty;
}

public class IncidenteSeguridad
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Ingrese el tipo de evento.")]
    public string TipoEvento { get; set; } = string.Empty;

    public string ModuloAfectado { get; set; } = string.Empty;
    public string NivelRiesgo { get; set; } = "Medio";
    public string DatosPotencialmenteAfectados { get; set; } = string.Empty;
    public string AccionesContencion { get; set; } = string.Empty;
    public string Estado { get; set; } = "Abierto";
}

public class SolicitudCitaTemporal
{
    [Required(ErrorMessage = "Seleccione el tipo de documento.")]
    public string TipoDocumento { get; set; } = "Cédula";

    [Required(ErrorMessage = "Ingrese el número de identificación.")]
    public string NumeroDocumento { get; set; } = string.Empty;

    public string NombrePaciente { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione la modalidad.")]
    public string Modalidad { get; set; } = "Consultorio";

    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "Ingrese la hora.")]
    public string Hora { get; set; } = "09:00";

    public string Servicio { get; set; } = "Atención podológica integral";
    public string DomicilioRegistrado { get; set; } = string.Empty;
    public string DireccionDomicilio { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public bool AceptaAvisoPrivacidad { get; set; }
}
