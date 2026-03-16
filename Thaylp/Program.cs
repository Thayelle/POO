using System;

namespace AulaPOO
{
    // Classe base
    internal class PessoaFisica
    {
        public string nome;
        public string cpf;

        public void ListarPessoa()
        {
            Console.WriteLine("Nome: " + nome);
            Console.WriteLine("CPF: " + cpf);
        }
    }

    // Classe Professor herdando PessoaFisica
    internal class Professor : PessoaFisica
    {
        public string formacao;
        public string cargo;
        public double salario;

        public void ListarProfessor()
        {
            Console.WriteLine("Formação acadêmica: " + formacao);
            Console.WriteLine("Cargo na instituição: " + cargo);
            Console.WriteLine("Salário: " + salario);
        }

        public void CadastraDisciplina()
        {
            Console.WriteLine("Em qual disciplina deseja cadastrar o professor?");
            string disciplina = Console.ReadLine();

            Console.WriteLine("O professor foi cadastrado na disciplina " + disciplina);
        }
    }

    // Classe principal
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();

            Console.WriteLine("Digite o nome do professor:");
            professor.nome = Console.ReadLine();

            Console.WriteLine("Digite o CPF:");
            professor.cpf = Console.ReadLine();

            Console.WriteLine("Digite a formação:");
            professor.formacao = Console.ReadLine();

            Console.WriteLine("Digite o cargo:");
            professor.cargo = Console.ReadLine();

            Console.WriteLine("Digite o salário:");
            professor.salario = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\n--- Dados do Professor ---");

            professor.ListarPessoa();
            professor.ListarProfessor();
            professor.CadastraDisciplina();
        }
    }
}