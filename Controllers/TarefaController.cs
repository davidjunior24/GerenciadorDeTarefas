using Microsoft.AspNetCore.Mvc;
using GerenciadorDeTarefas.Data;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeTarefas.Dtos;
using GerenciadorDeTarefas.Models;


namespace GerenciadorDeTarefas.Controllers
{
    public class TarefaController : Controller
    {
        private readonly AppDbContext _context;

        public TarefaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Route("tarefas/cadastrar")]
        public IActionResult CadastrarTarefa([FromBody] CadastrarTarefaDto dto)
        {
            if (dto == null) return BadRequest("Dados inválidos");
            int idUsuarioLogado = 1;

            // Aqui acontece o preenchimento automático!
           

            DateTime HoraNow = DateTime.Now;

            var tarefa = new Tarefa(dto.Nome, dto.Descricao, HoraNow, dto.Status);

            tarefa.UsuarioId = idUsuarioLogado;
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();

            return Ok();
        }
        [HttpGet]
        [Route("tarefas/ofensiva")]
        public IActionResult ViewOfensiva(int id)
        {
            int ofensiva = _context.GetOfensiva(id);
            _context.SaveChanges();
            return Ok(ofensiva);
        }

        [HttpGet]
        [Route("tarefas/buscar_por_id)")]
        public IActionResult BuscarTarefa(int id)
        {
            var tarefa = _context.GetTarefa(id);

            return Ok(tarefa);
        }

        [HttpGet]
        [Route("tarefas/listar")]
        public IActionResult ListarTarefas(int usuarioId)
        {
            var tarefa = _context.GetListarTarefas(usuarioId);
          
            return Ok(tarefa);
        }

        [HttpGet]
        [Route("tarefas/remover")]
        public IActionResult RemoverTarefa(int id)
        {
            var tarefa = _context.GetTarefa(id);

            _context.Tarefas.Remove(tarefa);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut]
        [Route("tarefas/atualizar/status")]
        public IActionResult AtualizarTarefaStatus(int id, string status)
        {
            _context.PutStatus(id, status);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut]
        [Route("tarefas/atualizar/nome")]
        public IActionResult AtualizarTarefaNome(int id, string nome)
        {
            _context.PutNome(id, nome);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut]
        [Route("tarefas/atualizar/descricao")]
        public IActionResult AtualizarTarefaDescricao(int id, string descricao)
        {
            _context.PutDescricao(id, descricao);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut]
        [Route("tarefas/concluir")]
        public IActionResult ConcluirTarefa(int id)
        {
            var horaTermino = DateTime.Now;
            _context.PutConcluirTarefa(id, horaTermino);
            _context.SaveChanges();

            return Ok();
            
        }

        [HttpGet]
        [Route("tarefas/historico")]
        public List<Tarefa> VerHistoricoTarefaFinalizada(DateTime inicio, DateTime fim, string status)
        {
            var tarefa = _context.GetHistorico(inicio, fim, status);

            return tarefa; 
        }
    }
}
