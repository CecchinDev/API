using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto{Id=1, Nome="Notebook", Preco=3500},
            new Produto{Id=2, Nome="Mouse", Preco=50},
        };

        [HttpGet("ObterTodosOsProdutos")]

        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }
    }
}