
using PodoFlowFront.Models;

namespace PodoFlowFront.Services;

public class MockDataService
{
    private int _pacienteId = 2;
    private int _citaId = 3;
    private int _ingresoId = 1;
    private int _insumoId = 5;
    private int _pagoId = 1;
    private int _auditoriaId = 4;
    private int _solicitudDerechoId = 1;
    private int _incidenteId = 1;

    public List<Paciente> Pacientes { get; } = new();
    public List<Cita> Citas { get; } = new();
    public List<IngresoClinico> IngresosClinicos { get; } = new();
    public List<Insumo> Inventario { get; } = new();
    public List<Pago> Pagos { get; } = new();
    public List<Auditoria> Auditorias { get; } = new();
    public List<SolicitudDerecho> SolicitudesDerechos { get; } = new();
    public List<IncidenteSeguridad> Incidentes { get; } = new();

    public SolicitudCitaTemporal SolicitudCita { get; set; } = new();
    public Cita? UltimaCitaSolicitada { get; set; }

    public List<string> Servicios { get; } = new()
    {
        "Atención podológica integral",
        "Quiropodia",
        "Pie diabético / pie de riesgo",
        "Podología pediátrica",
        "Podología geriátrica",
        "Podología deportiva",
        "Evaluación de marcha",
        "Tratamiento de onicomicosis",
        "Tratamiento de onicocriptosis",
        "Helomas / callosidades",
        "Ortesis personalizada"
    };

    public MockDataService()
    {
        Seed();
    }

    private void Seed()
    {
        Pacientes.AddRange(new[]
        {
            new Paciente
            {
                Id = 1,
                TipoDocumento = "Cédula",
                NumeroDocumento = "1723456789",
                Nombres = "María Fernanda",
                Apellidos = "López Andrade",
                FechaNacimiento = new DateTime(1985, 4, 12),
                Genero = "Femenino",
                Correo = "maria.lopez@email.com",
                Telefono = "022345678",
                Celular = "0991112223",
                Direccion = "San Isidro del Inca, Quito",
                Antecedentes = "Paciente con control preventivo de pie diabético.",
                ConsentimientoAtencion = true,
                ConsentimientoRecordatorios = true,
                ConsentimientoAnaliticaSeudonimizada = true
            },
            new Paciente
            {
                Id = 2,
                TipoDocumento = "Cédula",
                NumeroDocumento = "1755512345",
                Nombres = "Carlos Andrés",
                Apellidos = "Mena Paredes",
                FechaNacimiento = new DateTime(1994, 9, 2),
                Genero = "Masculino",
                Correo = "carlos.mena@email.com",
                Telefono = "022222333",
                Celular = "0987654321",
                Direccion = "Carcelén, Quito",
                Antecedentes = "Deportista amateur. Requiere evaluación de marcha.",
                ConsentimientoAtencion = true,
                ConsentimientoRecordatorios = true,
                ConsentimientoAnaliticaSeudonimizada = false
            }
        });

        Citas.AddRange(new[]
        {
            new Cita
            {
                Id = 1,
                PacienteId = 1,
                Fecha = DateTime.Today,
                Hora = "09:00",
                Modalidad = "Consultorio",
                Servicio = "Pie diabético / pie de riesgo",
                Estado = "Confirmada",
                Observaciones = "Control preventivo mensual."
            },
            new Cita
            {
                Id = 2,
                PacienteId = 2,
                Fecha = DateTime.Today,
                Hora = "11:00",
                Modalidad = "Consultorio",
                Servicio = "Evaluación de marcha",
                Estado = "Solicitada",
                Observaciones = "Paciente deportista."
            },
            new Cita
            {
                Id = 3,
                PacienteId = 1,
                Fecha = DateTime.Today.AddDays(2),
                Hora = "15:30",
                Modalidad = "Domicilio",
                Servicio = "Quiropodia",
                Estado = "Confirmada",
                DireccionAtencion = "San Isidro del Inca, Quito"
            }
        });

        IngresosClinicos.Add(new IngresoClinico
        {
            Id = 1,
            PacienteId = 1,
            Fecha = DateTime.Today.AddDays(-20),
            MotivoConsulta = "Control de pie diabético.",
            DiagnosticoReferencial = "Revisión preventiva sin signos de alarma.",
            ProcedimientoRealizado = "Limpieza podológica, revisión de sensibilidad y educación preventiva.",
            Observaciones = "Se recomienda control mensual.",
            InsumosUsados = new List<UsoInsumo>
            {
                new UsoInsumo { InsumoId = 1, InsumoNombre = "Guantes de nitrilo", Cantidad = 1, Unidad = "par" },
                new UsoInsumo { InsumoId = 2, InsumoNombre = "Gasas estériles", Cantidad = 3, Unidad = "unidad" }
            }
        });

        Inventario.AddRange(new[]
        {
            new Insumo { Id = 1, Nombre = "Guantes de nitrilo", Categoria = "Bioseguridad", StockActual = 18, StockMinimo = 20, Unidad = "par" },
            new Insumo { Id = 2, Nombre = "Gasas estériles", Categoria = "Curación", StockActual = 80, StockMinimo = 30, Unidad = "unidad" },
            new Insumo { Id = 3, Nombre = "Alcohol antiséptico", Categoria = "Bioseguridad", StockActual = 2, StockMinimo = 3, Unidad = "frasco" },
            new Insumo { Id = 4, Nombre = "Bisturí podológico", Categoria = "Instrumental", StockActual = 12, StockMinimo = 5, Unidad = "unidad" },
            new Insumo { Id = 5, Nombre = "Crema hidratante podológica", Categoria = "Producto", StockActual = 6, StockMinimo = 4, Unidad = "unidad" }
        });

        Pagos.Add(new Pago
        {
            Id = 1,
            PacienteId = 1,
            CitaId = 1,
            Fecha = DateTime.Today,
            Servicio = "Pie diabético / pie de riesgo",
            Valor = 25,
            Metodo = "Efectivo",
            Estado = "Pagado",
            Referencia = "Comprobante físico #001"
        });

        Auditorias.AddRange(new[]
        {
            new Auditoria { Id = 1, Fecha = DateTime.Now.AddHours(-2), Usuario = "admin@todopie.ec", Modulo = "Autenticación", Accion = "Inicio de sesión", Resultado = "Correcto", Detalle = "Acceso con credenciales válidas." },
            new Auditoria { Id = 2, Fecha = DateTime.Now.AddHours(-1), Usuario = "admin@todopie.ec", Modulo = "Pacientes", Accion = "Consulta", Resultado = "Correcto", Detalle = "Consulta de listado de pacientes." },
            new Auditoria { Id = 3, Fecha = DateTime.Now.AddMinutes(-35), Usuario = "admin@todopie.ec", Modulo = "Historial clínico", Accion = "Lectura", Resultado = "Correcto", Detalle = "Consulta autorizada de historial clínico." },
            new Auditoria { Id = 4, Fecha = DateTime.Now.AddMinutes(-10), Usuario = "admin@todopie.ec", Modulo = "Inventario", Accion = "Alerta", Resultado = "Correcto", Detalle = "Sistema detectó stock bajo." }
        });

        SolicitudesDerechos.Add(new SolicitudDerecho
        {
            Id = 1,
            PacienteId = 1,
            TipoDerecho = "Acceso",
            FechaRecepcion = DateTime.Today.AddDays(-1),
            Estado = "En revisión",
            Descripcion = "Paciente solicita conocer qué datos personales se encuentran registrados.",
            ResponsableAtencion = "Podóloga / Administradora"
        });

        Incidentes.Add(new IncidenteSeguridad
        {
            Id = 1,
            Fecha = DateTime.Today.AddDays(-3),
            TipoEvento = "Intento fallido de acceso",
            ModuloAfectado = "Autenticación",
            NivelRiesgo = "Bajo",
            DatosPotencialmenteAfectados = "No aplica. No hubo acceso a datos.",
            AccionesContencion = "Registro en bitácora y revisión de intentos fallidos.",
            Estado = "Cerrado"
        });
    }

    public IEnumerable<Paciente> BuscarPacientes(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return Pacientes.Where(p => p.Estado == "Activo").OrderBy(p => p.Apellidos);

        texto = texto.Trim().ToLower();

        return Pacientes
            .Where(p => p.Estado == "Activo")
            .Where(p =>
                p.NumeroDocumento.ToLower().Contains(texto) ||
                p.Nombres.ToLower().Contains(texto) ||
                p.Apellidos.ToLower().Contains(texto))
            .OrderBy(p => p.Apellidos);
    }

    public Paciente? GetPaciente(int id)
    {
        return Pacientes.FirstOrDefault(p => p.Id == id);
    }

    public Paciente? FindPacienteByDocumento(string documento)
    {
        return Pacientes.FirstOrDefault(p => p.NumeroDocumento == documento && p.Estado == "Activo");
    }

    public void SavePaciente(Paciente paciente)
    {
        if (paciente.Id == 0)
        {
            paciente.Id = ++_pacienteId;
            Pacientes.Add(paciente);
            AddAudit("Pacientes", "Creación", $"Paciente {paciente.NumeroDocumento} registrado.");
        }
        else
        {
            var index = Pacientes.FindIndex(p => p.Id == paciente.Id);

            if (index >= 0)
            {
                Pacientes[index] = paciente;
                AddAudit("Pacientes", "Actualización", $"Paciente {paciente.NumeroDocumento} actualizado.");
            }
        }
    }

    public void BajaLogicaPaciente(int id)
    {
        var paciente = GetPaciente(id);

        if (paciente is null)
            return;

        paciente.Estado = "Inactivo";
        AddAudit("Pacientes", "Baja lógica", $"Paciente {paciente.NumeroDocumento} marcado como inactivo. No se eliminó físicamente.");
    }

    public IEnumerable<Cita> CitasHoy()
    {
        return Citas
            .Where(c => c.Fecha.Date == DateTime.Today)
            .OrderBy(c => c.Hora);
    }

    public IEnumerable<Cita> CitasOrdenadas()
    {
        return Citas
            .OrderBy(c => c.Fecha)
            .ThenBy(c => c.Hora);
    }

    public Cita? GetCita(int id)
    {
        return Citas.FirstOrDefault(c => c.Id == id);
    }

    public void SaveCita(Cita cita)
    {
        if (cita.Id == 0)
        {
            cita.Id = ++_citaId;
            Citas.Add(cita);
            AddAudit("Citas", "Creación", $"Cita creada para paciente ID {cita.PacienteId}.");
        }
        else
        {
            var index = Citas.FindIndex(c => c.Id == cita.Id);

            if (index >= 0)
            {
                Citas[index] = cita;
                AddAudit("Citas", "Actualización", $"Cita ID {cita.Id} actualizada.");
            }
        }
    }

    public void DeleteCita(int id)
    {
        var cita = GetCita(id);

        if (cita is null)
            return;

        Citas.Remove(cita);
        AddAudit("Citas", "Cancelación", $"Cita ID {id} cancelada desde agenda.");
    }

    public Cita CrearCitaPublica()
    {
        var paciente = FindPacienteByDocumento(SolicitudCita.NumeroDocumento);

        if (paciente is null)
        {
            paciente = new Paciente
            {
                Id = ++_pacienteId,
                TipoDocumento = SolicitudCita.TipoDocumento,
                NumeroDocumento = SolicitudCita.NumeroDocumento,
                Nombres = "Paciente",
                Apellidos = "por registrar",
                Correo = string.Empty,
                Celular = string.Empty,
                Direccion = SolicitudCita.DireccionDomicilio,
                ConsentimientoAtencion = SolicitudCita.AceptaAvisoPrivacidad,
                ConsentimientoRecordatorios = false,
                ConsentimientoAnaliticaSeudonimizada = false
            };

            Pacientes.Add(paciente);
        }

        var cita = new Cita
        {
            Id = ++_citaId,
            PacienteId = paciente.Id,
            Fecha = SolicitudCita.Fecha ?? DateTime.Today,
            Hora = SolicitudCita.Hora,
            Modalidad = SolicitudCita.Modalidad,
            Servicio = SolicitudCita.Servicio,
            Estado = "Solicitada",
            DireccionAtencion = SolicitudCita.Modalidad == "Domicilio"
                ? SolicitudCita.DireccionDomicilio
                : "Consultorio TODO PIE - San Isidro del Inca",
            Observaciones = SolicitudCita.Observaciones
        };

        Citas.Add(cita);
        UltimaCitaSolicitada = cita;

        AddAudit("Solicitud pública de cita", "Creación", $"Solicitud de cita pública registrada para documento {SolicitudCita.NumeroDocumento}.");

        SolicitudCita = new SolicitudCitaTemporal();

        return cita;
    }

    public IEnumerable<IngresoClinico> GetIngresos(int pacienteId)
    {
        return IngresosClinicos
            .Where(i => i.PacienteId == pacienteId)
            .OrderByDescending(i => i.Fecha);
    }

    public void AddIngreso(IngresoClinico ingreso)
    {
        ingreso.Id = ++_ingresoId;
        IngresosClinicos.Add(ingreso);

        foreach (var usado in ingreso.InsumosUsados)
        {
            var insumo = GetInsumo(usado.InsumoId);

            if (insumo is not null)
                insumo.StockActual = Math.Max(0, insumo.StockActual - usado.Cantidad);
        }

        AddAudit("Historial clínico", "Creación", $"Nuevo ingreso clínico para paciente ID {ingreso.PacienteId}. Se descontaron insumos si aplicaba.");
    }

    public IEnumerable<Insumo> StockBajo()
    {
        return Inventario.Where(i => i.StockActual <= i.StockMinimo);
    }

    public Insumo? GetInsumo(int id)
    {
        return Inventario.FirstOrDefault(i => i.Id == id);
    }

    public void SaveInsumo(Insumo insumo)
    {
        if (insumo.Id == 0)
        {
            insumo.Id = ++_insumoId;
            Inventario.Add(insumo);
            AddAudit("Inventario", "Creación", $"Insumo {insumo.Nombre} registrado.");
        }
        else
        {
            var index = Inventario.FindIndex(i => i.Id == insumo.Id);

            if (index >= 0)
            {
                Inventario[index] = insumo;
                AddAudit("Inventario", "Actualización", $"Insumo {insumo.Nombre} actualizado.");
            }
        }
    }

    public void RegistrarPago(Pago pago)
    {
        pago.Id = ++_pagoId;
        Pagos.Add(pago);
        AddAudit("Pagos", "Creación", $"Pago registrado por USD {pago.Valor:N2}.");
    }

    public void RegistrarSolicitudDerecho(SolicitudDerecho solicitud)
    {
        solicitud.Id = ++_solicitudDerechoId;
        SolicitudesDerechos.Add(solicitud);
        AddAudit("Derechos del titular", "Creación", $"Solicitud de derecho {solicitud.TipoDerecho} registrada.");
    }

    public void RegistrarIncidente(IncidenteSeguridad incidente)
    {
        incidente.Id = ++_incidenteId;
        Incidentes.Add(incidente);
        AddAudit("Incidentes de seguridad", "Creación", $"Incidente {incidente.TipoEvento} registrado.");
    }

    public void AddAudit(string modulo, string accion, string detalle, string resultado = "Correcto")
    {
        Auditorias.Insert(0, new Auditoria
        {
            Id = ++_auditoriaId,
            Fecha = DateTime.Now,
            Usuario = "admin@todopie.ec",
            Modulo = modulo,
            Accion = accion,
            Resultado = resultado,
            Ip = "127.0.0.1",
            Detalle = detalle
        });
    }
}
