using Microsoft.AspNetCore.Mvc;
using GerenciadorDeTarefas.Infraestrutura;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeTarefas.Models;
using GerenciadorDeTarefas.Application.DTOs;
using GerenciadorDeTarefas.Application.Interfaces;


namespace GerenciadorDeTarefas.Controllers
{
    public class TarefaController : Controller
    {
        private readonly ITarefaService _taf;

        public TarefaController(ITarefaService taf) //violando o principio DIP
        {
            _taf = taf;
        }

        [HttpPost]
        [Route("tarefas/cadastrar")]
        public IActionResult CadastrarTarefa([FromBody] CadastrarTarefaDto dto)
        {
           var tarefa = _taf.CadastrarTarefa(dto);

            return Ok(tarefa);
        }


        [HttpGet]
        [Route("tarefas/listar")]
        public IActionResult ListarTarefas(int usuarioId)
        {
            var tarefa = _taf.GetListarTarefas(usuarioId);
          
            return Ok(tarefa);
        }

        [HttpDelete]
        [Route("tarefas/remover")]
        public IActionResult RemoverTarefa(int id)
        {
           _taf.RemoverTarefa(id);
            return Ok();
        }


        [HttpPut]
        [Route("tarefas/concluir")]
        public IActionResult ConcluirTarefa(int id)
        {
            _taf.ConcluirTarefa(id);
            return Ok();
        }

        [HttpGet]
        [Route("tarefas/historico")]
        public List<Tarefa> VerHistoricoTarefaFinalizada(DateTime inicio, DateTime fim, string status,int id)
        {
            var tarefa = _taf.GetHistorico(inicio, fim, status,id);

            return tarefa; 
        }
    }
}
