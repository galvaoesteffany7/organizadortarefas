using System;

namespace OrganizadorTarefas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Polimorfismo: variáveis do tipo Tarefa guardando objetos derivados
            Tarefa pessoal = new TarefaPessoal("Arrumar o quarto", "Casa");
            Tarefa escolar = new TarefaEscolar("Fazer lista de exercícios", "Programação", new DateTime(2026, 12, 11));

            Console.WriteLine("=== TAREFAS CADASTRADAS ===\n");
            pessoal.ExibirDados();
            Console.WriteLine();
            escolar.ExibirDados();

            pessoal.MarcarComoConcluida();

            Console.WriteLine("\n=== APÓS CONCLUIR A TAREFA PESSOAL ===\n");
            pessoal.ExibirDados();
            Console.WriteLine();
            escolar.ExibirDados();
        }
    }
}
