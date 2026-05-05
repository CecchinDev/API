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
    public class CidadeController : ControllerBase
    {
        private static Cidade cidade = new Cidade()
         { Id = 1, Nome = "Caxias do Sul" };

        [HttpGet("MostrarUmaCidade")]
        public ActionResult<IEnumerable<Cidade>> GetTodos()
        {
            return Ok(cidade);
        }
    }
}