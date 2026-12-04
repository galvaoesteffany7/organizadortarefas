using System;

namespace OrganizadorTarefas
{
    public abstract class Tarefa
    {
        // Encapsulamento: só a própria classe altera os valores
        public string Descricao { get; private set; }
        public bool Concluida { get; private set; }

        protected Tarefa(string descricao)
        {
            Descricao = descricao;
            Concluida = false;
        }

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        public virtual void ExibirDados()
        {
            Console.WriteLine($"Descrição: {Descricao}");
            Console.WriteLine($"Concluída: {(Concluida ? "Sim" : "Não")}");
        }
    }
}
