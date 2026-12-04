using System;

namespace OrganizadorTarefas
{
    public class TarefaEscolar : Tarefa
    {
        public string Materia { get; private set; }
        public DateTime DataEntrega { get; private set; }

        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega) : base(descricao)
        {
            Materia = materia;
            DataEntrega = dataEntrega;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("--- Tarefa Escolar ---");
            base.ExibirDados();
            Console.WriteLine($"Matéria: {Materia}");
            Console.WriteLine($"Data de entrega: {DataEntrega:dd'/'MM'/'yyyy}");
        }
    }
}
