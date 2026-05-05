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

    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
            new Livro{Id= 1, Nome = "Clean Code"},
            new Livro{Id= 2, Nome = "Dom Casmurro"},
            new Livro{Id= 3, Nome = "O Hobbit"},
            new Livro{Id= 4, Nome = "Veryti"}
        };

        [HttpGet("Livros")]
        public ActionResult<string> Get()
        {
            return Ok($"{livros[0].Nome}, {livros[1].Nome}, {livros[2].Nome}");
        }
    }
}