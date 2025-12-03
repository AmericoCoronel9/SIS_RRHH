using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace SistemaRRHH.BLL.Implementacion
{
    public class HorarioService : IHorarioService
    {
        private readonly IHorarioRepository _repoHorario;

        public HorarioService(IHorarioRepository repoHorario)
        {
            _repoHorario = repoHorario;
        }

        public async Task<List<Horario>> ObtenerTodos()
        {
            var query = await _repoHorario.ObtenerTodos();
            return await query.OrderBy(h => h.Nombre).ToListAsync();
        }

        public async Task<Horario> ObtenerPorId(int id)
        {
            return await _repoHorario.Obtener(id);
        }

        public async Task<bool> Crear(Horario horario)
        {
            // CORRECCIÓN: Eliminamos .Value y .HasValue
            // Al ser TimeOnly, se operan directamente.

            TimeSpan duracion = horario.HoraSalida - horario.HoraEntrada;

            // Si sale negativo (ej: entra 10pm y sale 6am), sumamos 24h
            if (duracion.TotalHours < 0)
            {
                duracion = duracion.Add(TimeSpan.FromHours(24));
            }

            // Restamos 1 hora de refrigerio (lógica opcional, ajusta si quieres)
            // Usamos Math.Max para evitar negativos si el turno es menor a 1h
            horario.HorasTrabajo = (decimal)Math.Max(0, duracion.TotalHours - 1);

            horario.Estado = "Activo";
            return await _repoHorario.Insertar(horario);
        }

        public async Task<bool> Editar(Horario horario)
        {
            // CORRECCIÓN: Misma lógica aquí, acceso directo sin .Value
            TimeSpan duracion = horario.HoraSalida - horario.HoraEntrada;

            if (duracion.TotalHours < 0)
            {
                duracion = duracion.Add(TimeSpan.FromHours(24));
            }

            horario.HorasTrabajo = (decimal)Math.Max(0, duracion.TotalHours - 1);

            return await _repoHorario.Actualizar(horario);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoHorario.Eliminar(id);
        }
    }
}
