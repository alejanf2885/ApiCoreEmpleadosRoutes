using ApiCoreEmpleadosRoutes.Repositories;
using Microsoft.AspNetCore.Mvc;
using NugetApiModels.Models;

namespace ApiCoreEmpleadosRoutes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private EmpleadoRepository repoEmpleados;

        public EmpleadosController(EmpleadoRepository repoEmpleados)
        {
            this.repoEmpleados = repoEmpleados;
        }

        [HttpGet]
        public async Task<ActionResult<List<Empleado>>> Get()
        {
            List<Empleado> empleados = await this.repoEmpleados.GetAsync();
            return Ok(empleados);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> Get(int id)
        {
            Empleado empleado = await this.repoEmpleados.GetAsync(id);

            if (empleado != null)
            {
                return Ok(empleado);
            }
            else
            {
                return NotFound();

            }
        }


        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<string>>> Oficios()
        {
            List<string> oficios = await this.repoEmpleados.GetOficiosAsync();
            return Ok(oficios);
        }

        [HttpGet]
        [Route("[action]/{oficio}")]
        public async Task<ActionResult<List<Empleado>>> EmpleadosOficio(string oficio)
        {
            List<Empleado> empleados = await this.repoEmpleados.GetEmpleadosOficioAsync(oficio);
            return Ok(empleados);
        }


        [HttpGet]
        [Route("[action]/{salario}/{idDepartamento}")]
        public async Task<ActionResult<List<Empleado>>> EmpleadosSalarioDepartamento(int salario, int idDepartamento)
        {
            List<Empleado> empleados = await this.repoEmpleados.GetEmpleadosSalarioDepartamentoAsync(salario, idDepartamento);
            return Ok(empleados);
        }


    }
}
