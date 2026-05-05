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
    public class MensagemController : ControllerBase
    {
        [HttpGet("MostrarMensagem")]
        public ActionResult Get()
        {
            return Ok("Bem-vindo à API .NET 8.");
        }
    }
}