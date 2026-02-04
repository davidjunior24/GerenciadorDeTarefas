using GerenciadorDeTarefas.Application.DTOs;
using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Application.Interfaces
{
    public interface ITarefaService //Representa a lógica / casos de uso do sistema
    {
        public List<Tarefa> GetListarTarefas(int usuarioId);
        public Tarefa GetTarefa(int id);
        public Usuario GetUsuario(int id);
        public void ConcluirTarefa(int id);
        public List<Tarefa> GetHistorico(DateTime inicio, DateTime fim, string status, int id);
        public Tarefa CadastrarTarefa(CadastrarTarefaDto dto);
        public void RemoverTarefa(int id);

    }
}
