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

    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
        {
            new Filme{Id= 1, Nome = "Vingadores"},
            new Filme{Id= 2, Nome = "Matrix"},
            new Filme{Id= 3, Nome = "Interestelar"},
            new Filme{Id= 4, Nome = "A Empregada"}
        };

        [HttpGet("Filmes")]
        public ActionResult<string> Get()
        {
            return Ok($"{filmes[0].Nome}, {filmes[1].Nome}, {filmes[2].Nome}");
        }
    }
}