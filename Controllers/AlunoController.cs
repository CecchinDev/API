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

    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno{Id=1, Nome="Mariana", Nota=9},
            new Aluno{Id=2, Nome="Adriano", Nota=10},
            new Aluno{Id=3, Nome="Nicoly", Nota=8}
        };

        [HttpGet("ListarTodosAlunos")]

        public ActionResult<IEnumerable<Aluno>> GetTodos()
        {
            return Ok(alunos);
        }
    }
}