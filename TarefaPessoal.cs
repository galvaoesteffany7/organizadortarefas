using System;

namespace OrganizadorTarefas
{
    public class TarefaPessoal : Tarefa
    {
        public string Categoria { get; private set; }

        public TarefaPessoal(string descricao, string categoria) : base(descricao)
        {
            Categoria = categoria;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("--- Tarefa Pessoal ---");
            base.ExibirDados();
            Console.WriteLine($"Categoria: {Categoria}");
        }
    }
}
