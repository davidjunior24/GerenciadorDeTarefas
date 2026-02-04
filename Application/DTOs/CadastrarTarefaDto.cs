namespace GerenciadorDeTarefas.Application.DTOs
{
    public class CadastrarTarefaDto
    {
        
        public string Nome { get; set; }
        public string Descricao { get; set; }

        public string Status = "Em Aberto";
    }
}
