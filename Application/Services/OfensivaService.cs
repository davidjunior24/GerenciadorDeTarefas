using GerenciadorDeTarefas.Application.Interfaces;
using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Application.Services
{
    public class OfensivaService : IOfensivaService
    {
        private readonly IOfensivaRepository _repo_ofensiva;

        public OfensivaService(IOfensivaRepository repo_ofensiva)
        {
            _repo_ofensiva = repo_ofensiva;
        }

        public int GetOfensiva(int id)
        {
            var usuario = _repo_ofensiva.GetUsuario(id);
            if (usuario == null) return 0;

            DateTime ontem = DateTime.Now.Date.AddDays(-1);
            var Tarefas = _repo_ofensiva.CopiaTarefasDb();

            // Verifica se EXISTE ao menos uma tarefa finalizada ontem para ESTE usuário
            bool fezTarefaOntem = Tarefas.Any(t =>
                t.UsuarioId == id &&
                t.Status == "Finalizado" &&
                t.Data_fim.Date == ontem);

            if (fezTarefaOntem)
            {
                return usuario.Ofensiva;
            }

            // Se não fez ontem, mas a última conclusão foi HOJE, mantém a ofensiva
            if (usuario.UltimaDataConclusao.Date == DateTime.Now.Date)
            {
                return usuario.Ofensiva;
            }

            // Caso contrário, a ofensiva expirou
            usuario.Ofensiva = 0;
            _repo_ofensiva.UpdateOfensiva(usuario);
            return 0;
        }
    }
}
