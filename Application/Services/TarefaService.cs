using GerenciadorDeTarefas.Application.DTOs;
using GerenciadorDeTarefas.Application.Interfaces;
using GerenciadorDeTarefas.Infraestrutura;
using GerenciadorDeTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Application.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _repo;

        public TarefaService(ITarefaRepository repo) //com essa variavel irei acessar o banco de dados
        {
            _repo = repo;
        }

        public Tarefa CadastrarTarefa(CadastrarTarefaDto dto)
        {
            int idUsuarioLogado = 1;
            DateTime HoraNow = DateTime.Now;
            var tarefa = new Tarefa(dto.Nome, dto.Descricao, HoraNow, dto.Status);
            tarefa.UsuarioId = idUsuarioLogado;

            _repo.Add(tarefa);
            return tarefa;
        }

        public List<Tarefa> GetListarTarefas(int usuarioId)
        {
            var hoje = DateTime.Now.Date;
            var lista = _repo.Listar(usuarioId, hoje);
            return lista;
        }

        public Tarefa GetTarefa(int id)
        {
            var tarefa = _repo.GetTarefa(id);
            return tarefa;
        }
        public void RemoverTarefa(int id)
        {
            Tarefa tarefa = GetTarefa(id);
            _repo.Delete(tarefa);
        }
        public Usuario GetUsuario(int id)
        {
            var usuario = _repo.GetUsuario(id);
            return usuario;
        }

        public void ConcluirTarefa(int id)
        {
            var horaTermino = DateTime.Now;
            var tarefa = GetTarefa(id);
            var usuario = GetUsuario(tarefa.UsuarioId);

            if (horaTermino.Date.AddDays(-1) == usuario.UltimaDataConclusao.Date) usuario.Ofensiva++;
            usuario.UltimaDataConclusao = horaTermino; //atualizando sempre a hora da ultima tarefa concluida

            _repo.UpdateUsuario(usuario);
            tarefa.Data_fim = horaTermino;
            tarefa.Status = "Finalizado";
            _repo.UpdateTarefa(tarefa);
        }

        public List<Tarefa> GetHistorico(DateTime inicio, DateTime fim, string status, int id)
        {
            var tarefas = _repo.CopiaTarefasDb();
            List<Tarefa> lista = new List<Tarefa>();
            var hora = DateTime.Now;
            foreach (Tarefa tarefa in tarefas)
            {
                if (tarefa.UsuarioId == id && tarefa.Status.ToUpper() == status.ToUpper() && tarefa.Data_inicio.Date >= inicio.Date && tarefa.Data_fim.Date <= fim.Date)
                {
                    lista.Add(tarefa);
                }

            }
            return lista;
        }
    }
}
