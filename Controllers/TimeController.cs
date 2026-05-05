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

    public class TimeController : ControllerBase
    {
        private static List<Time> times = new List<Time>()
        {
            new Time{Id= 1, Nome = "Internacional"},
            new Time{Id= 2, Nome = "Juventude"},
            new Time{Id= 3, Nome = "Vasco"},
            new Time{Id= 4, Nome = "Gremio"}
        };

        [HttpGet("TimesFutebol")]
        public ActionResult<string> Get()
        {
            return Ok($"{times[0].Nome}, {times[1].Nome}, {times[3].Nome}");
        }
    }
}