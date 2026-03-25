using ApiCoreEmpleadosRoutes.Data;
using Microsoft.EntityFrameworkCore;
using NugetApiModels.Models;
using System.Threading.Tasks;

namespace ApiCoreEmpleadosRoutes.Repositories
{
    public class EmpleadoRepository
    {
        private EmpleadosContext context;

        public EmpleadoRepository(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetAsync()
        {
            var consulta = from datos in this.context.Empleados
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Empleado> GetAsync(int id)
        {
            var consulta = from datos in this.context.Empleados
                           .Where(z => z.Id == id)
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public Task<List<string>> GetOficiosAsync()
        {
            var consulta = (from datos in this.context.Empleados
                            select datos.Oficio).Distinct();
            return consulta.ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosOficioAsync(string oficio)
        {
            var consulta = from datos in this.context.Empleados
                           .Where(z => z.Oficio.ToLower().Trim() == oficio.ToLower().Trim())
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosSalarioDepartamentoAsync(int salario, int idDepartamento)
        {
            var consulta = from datos in this.context.Empleados
                           .Where(z => z.Salario >= salario && z.DepartamentoId == idDepartamento)
                           select datos;
            return await consulta.ToListAsync();
        }

    }
}
