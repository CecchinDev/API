using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro{Id=1, Nome="Civic", Valor=70000, Disponivel=true},
            new Carro{Id=2, Nome="Gol", Valor=45000, Disponivel=false},
            new Carro{Id=3, Nome="T-CROSS", Valor=80000, Disponivel=true}
        };

        [HttpGet("CarrosDisponivel")]

        public ActionResult<IEnumerable<Carro>> GetTodos()
        {
            return Ok(carros);
        }
    }
}