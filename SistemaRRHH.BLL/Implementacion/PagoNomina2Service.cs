using SistemaRRHH.DAT.Implementacion;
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
    public interface IPagoNomina2Service
    {
        Task<List<Nomina>> ListarPagos();
        Task<List<PeriodosNomina>> ListarPeriodos();
        Task<List<ConceptosNomina>> ListarConceptos();

        Task<bool> CrearPeriodo(PeriodosNomina periodo);
        Task<bool> CrearConcepto(ConceptosNomina concepto);
        Task<bool> EliminarGenerico(string tabla, int id);

        Task<Nomina> CalcularYGuardar(int idEmpleado, int idPeriodo, decimal sueldoBase);
        Task<List<DetalleNomina>> VerDetalle(int idNomina);
    }

    // Implementación
    public class PagoNomina2Service : IPagoNomina2Service
    {
        private readonly IPagoNominaRepository _repoNomina;
        private readonly IPagoPeriodoRepository _repoPeriodo;
        private readonly IPagoConceptoRepository _repoConcepto;
        private readonly IPagoDetalleRepository _repoDetalle;
        private readonly IEmpleadoRepository _repoEmpleado;

        public PagoNomina2Service(
            IPagoNominaRepository repoNomina,
            IPagoPeriodoRepository repoPeriodo,
            IPagoConceptoRepository repoConcepto,
            IPagoDetalleRepository repoDetalle,
            IEmpleadoRepository repoEmpleado)
        {
            _repoNomina = repoNomina;
            _repoPeriodo = repoPeriodo;
            _repoConcepto = repoConcepto;
            _repoDetalle = repoDetalle;
            _repoEmpleado = repoEmpleado;
        }

        public async Task<List<Nomina>> ListarPagos()
        {
            var q = await _repoNomina.ObtenerTodos();
            return await q.OrderByDescending(x => x.IdNomina).ToListAsync();
        }

        public async Task<List<PeriodosNomina>> ListarPeriodos()
        {
            var q = await _repoPeriodo.ObtenerTodos();
            return await q.OrderByDescending(x => x.IdPeriodo).ToListAsync();
        }

        public async Task<List<ConceptosNomina>> ListarConceptos()
        {
            var q = await _repoConcepto.ObtenerTodos();
            return await q.Where(x => x.Estado == "activo").ToListAsync();
        }

        public async Task<bool> CrearPeriodo(PeriodosNomina periodo)
        {
            periodo.Estado = "Abierto";
            periodo.FechaCreacion = DateTime.Now;
            return await _repoPeriodo.Insertar(periodo);
        }

        public async Task<bool> CrearConcepto(ConceptosNomina concepto)
        {
            concepto.Estado = "activo";
            return await _repoConcepto.Insertar(concepto);
        }

        public async Task<bool> EliminarGenerico(string tabla, int id)
        {
            if (tabla == "Pago") return await _repoNomina.Eliminar(id);
            if (tabla == "Concepto") return await _repoConcepto.Eliminar(id);
            return false;
        }

        public async Task<List<DetalleNomina>> VerDetalle(int idNomina)
        {
            return await _repoDetalle.ObtenerPorNomina(idNomina);
        }

        // --- LÓGICA DE CÁLCULO ROBUSTA ---
        public async Task<Nomina> CalcularYGuardar(int idEmpleado, int idPeriodo, decimal sueldoBase)
        {
            // 1. Si no viene sueldo, buscar del cargo
            if (sueldoBase == 0)
            {
                var emp = await _repoEmpleado.Obtener(idEmpleado);
                sueldoBase = emp.IdCargoNavigation?.SalarioBase ?? 0;
            }

            // 2. Borrar si ya existe
            var anteriores = await _repoNomina.Consultar(n => n.IdEmpleado == idEmpleado && n.IdPeriodo == idPeriodo);
            var old = anteriores.FirstOrDefault();
            if (old != null) await _repoNomina.Eliminar(old.IdNomina);

            // 3. Crear Cabecera
            var nomina = new Nomina
            {
                IdEmpleado = idEmpleado,
                IdPeriodo = idPeriodo,
                SueldoBase = sueldoBase,
                FechaCalculo = DateTime.Now,
                Estado = "Generado",
                // Iniciales
                TotalIngresos = 0,
                TotalDescuentos = 0,
                TotalAportaciones = 0,
                SueldoNeto = 0
            };
            await _repoNomina.Insertar(nomina);

            // 4. Aplicar Conceptos (Reglas)
            var conceptos = await ListarConceptos();

            // Auto-Seed (Si no hay reglas, crea las básicas en memoria)
            if (!conceptos.Any())
            {
                conceptos.Add(new ConceptosNomina { Nombre = "Sueldo Básico", Tipo = "Ingreso", BaseCalculo = "Fijo", Valor = 0, IdConcepto = -1 });
                conceptos.Add(new ConceptosNomina { Nombre = "ONP (13%)", Tipo = "Descuento", BaseCalculo = "Porcentaje", Valor = 13, IdConcepto = -1 });
                conceptos.Add(new ConceptosNomina { Nombre = "Essalud (9%)", Tipo = "Aporte", BaseCalculo = "Porcentaje", Valor = 9, IdConcepto = -1 });
            }

            decimal tIngresos = 0, tDescuentos = 0, tAportes = 0;

            foreach (var c in conceptos)
            {
                decimal monto = 0;

                if (c.BaseCalculo == "Porcentaje")
                    monto = sueldoBase * ((c.Valor ?? 0) / 100);
                else
                {
                    // Si es fijo y dice sueldo, usa sueldo, sino el valor
                    if (c.Nombre.ToLower().Contains("sueldo")) monto = sueldoBase;
                    else monto = c.Valor ?? 0;
                }

                if (monto > 0)
                {
                    if (c.IdConcepto > 0) // Solo guarda detalle si el concepto existe en BD
                    {
                        await _repoDetalle.Insertar(new DetalleNomina
                        {
                            IdNomina = nomina.IdNomina,
                            IdConcepto = c.IdConcepto,
                            Monto = monto,
                            Cantidad = 1,
                            Observaciones = "Auto"
                        });
                    }

                    if (c.Tipo == "Ingreso") tIngresos += monto;
                    else if (c.Tipo == "Descuento") tDescuentos += monto;
                    else if (c.Tipo == "Aporte") tAportes += monto;
                }
            }

            // 5. Actualizar Totales
            nomina.TotalIngresos = tIngresos;
            nomina.TotalDescuentos = tDescuentos;
            nomina.TotalAportaciones = tAportes;
            nomina.SueldoNeto = tIngresos - tDescuentos;

            nomina.Essalud = tAportes;
            nomina.Onp = tDescuentos;

            await _repoNomina.Actualizar(nomina);
            return nomina;
        }
    }

}