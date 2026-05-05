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

    public class UsuarioController : ControllerBase
    {
        private static Usuario usuario = new Usuario()
        {
            Nome = "Thiago", Idade = 30
        };

        [HttpGet("MostrarUsuario")]

        public ActionResult<Usuario> GetTodos()
        {
            return Ok(usuario);
        }
    }
}