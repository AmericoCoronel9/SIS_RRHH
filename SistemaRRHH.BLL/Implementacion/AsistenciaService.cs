using SistemaRRHH.DAT.Implementacion;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.BLL.Interfaces;



namespace SistemaRRHH.BLL.Implementacion
{

    public interface IAsistenciaService
    {
        Task<List<Asistencia>> ObtenerHistorialDiario(DateTime fecha);
        Task<string> RegistrarMarcacion(int idEmpleado);
        Task<bool> AsignarHorario(int idEmpleado, int idHorario);
    }

    public class AsistenciaService : IAsistenciaService
    {
        private readonly IAsistenciaRepository _repoAsistencia;
        private readonly IEmpleadoHorarioRepository _repoEmpHorario;
        private readonly IHorarioRepository _repoHorario;

        public AsistenciaService(
            IAsistenciaRepository repoAsistencia,
            IEmpleadoHorarioRepository repoEmpHorario,
            IHorarioRepository repoHorario)
        {
            _repoAsistencia = repoAsistencia;
            _repoEmpHorario = repoEmpHorario;
            _repoHorario = repoHorario;
        }

        public async Task<List<Asistencia>> ObtenerHistorialDiario(DateTime fecha)
        {
            // Convertimos el DateTime del filtro a DateOnly para comparar con la BD
            var fechaBusqueda = DateOnly.FromDateTime(fecha);

            var query = await _repoAsistencia.ObtenerTodos();
            return await query.Where(a => a.Fecha == fechaBusqueda).ToListAsync();
        }

        public async Task<string> RegistrarMarcacion(int idEmpleado)
        {
            // 1. Usamos tipos modernos para el momento actual
            DateOnly fechaHoy = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly horaActual = TimeOnly.FromDateTime(DateTime.Now);

            // 2. Buscar registro de hoy
            var asistenciasHoy = await _repoAsistencia.Consultar(a => a.IdEmpleado == idEmpleado && a.Fecha == fechaHoy);
            var registro = asistenciasHoy.FirstOrDefault();

            // --- ESCENARIO A: REGISTRAR ENTRADA ---
            if (registro == null)
            {
                var nuevaAsistencia = new Asistencia
                {
                    IdEmpleado = idEmpleado,
                    Fecha = fechaHoy,
                    HoraEntrada = horaActual,
                    FechaRegistro = DateTime.Now,
                    Estado = "Presente"
                };

                // 3. Calcular Tardanza
                var asignaciones = await _repoEmpHorario.Consultar(eh => eh.IdEmpleado == idEmpleado);
                var asignacion = asignaciones.OrderByDescending(x => x.FechaAsignacion).FirstOrDefault();

                if (asignacion != null)
                {
                    var horario = await _repoHorario.Obtener(asignacion.IdHorario);

                    // CORRECCIÓN: Acceso directo a TimeOnly (sin .Value ni .HasValue porque es NOT NULL)
                    if (horario != null)
                    {
                        TimeOnly entradaHorario = horario.HoraEntrada;
                        int tolerancia = horario.MinutosTolerancia ?? 0;

                        var horaLimite = entradaHorario.AddMinutes(tolerancia);

                        if (horaActual > horaLimite)
                        {
                            nuevaAsistencia.Estado = "Tardanza";
                            // Resta de TimeOnly devuelve TimeSpan -> TotalMinutes
                            nuevaAsistencia.MinutosTardanza = (int)(horaActual - entradaHorario).TotalMinutes;
                        }
                    }
                }

                await _repoAsistencia.Insertar(nuevaAsistencia);
                return $"Entrada registrada a las {horaActual:HH:mm} ({nuevaAsistencia.Estado})";
            }

            // --- ESCENARIO B: REGISTRAR SALIDA ---
            else if (registro.HoraSalida == null)
            {
                registro.HoraSalida = horaActual;

                // 4. Calcular Horas Trabajadas
                // Asistencia.HoraEntrada puede ser nullable en la definición de la clase generada,
                // así que aquí sí usamos la comprobación segura.
                if (registro.HoraEntrada != null)
                {
                    // Convertimos explícitamente si es necesario o accedemos al valor
                    TimeOnly horaEntrada = registro.HoraEntrada.Value;

                    TimeSpan duracion = horaActual - horaEntrada;

                    // Ajuste turno nocturno (si sale al día siguiente)
                    if (duracion.TotalHours < 0)
                    {
                        duracion = duracion.Add(TimeSpan.FromHours(24));
                    }

                    registro.HorasTrabajadas = (decimal)duracion.TotalHours;
                }

                await _repoAsistencia.Actualizar(registro);
                return $"Salida registrada a las {horaActual:HH:mm}. Tiempo: {registro.HorasTrabajadas:N2} hrs.";
            }
            else
            {
                throw new Exception("El empleado ya cerró su turno de hoy.");
            }
        }

        public async Task<bool> AsignarHorario(int idEmpleado, int idHorario)
        {
            // CORRECCIÓN: Asignamos DateOnly.FromDateTime para que coincida con el tipo de la entidad
            var asignacion = new EmpleadosHorario
            {
                IdEmpleado = idEmpleado,
                IdHorario = idHorario,
                FechaAsignacion = DateOnly.FromDateTime(DateTime.Now)
            };
            return await _repoEmpHorario.Insertar(asignacion);
        }
    }






}
