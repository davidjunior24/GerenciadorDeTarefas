using GerenciadorDeTarefas.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Controllers
{
    public class OfensivaController : Controller
    {
        private readonly IOfensivaService _go;

        public OfensivaController(IOfensivaService go) //violando o principio DIP
        {
            _go = go;
        }

        [HttpGet]
        [Route("tarefas/ofensiva")]
        public IActionResult ViewOfensiva(int id) 
        {
            int ofensiva = _go.GetOfensiva(id);
            return Ok(ofensiva);
        }
    }
}
