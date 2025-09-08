using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite o nome do estudante:");

        // nome deve ser uma string
        string nome = Console.ReadLine();

        double soma = 0;

        //  loop deve rodar 3 vezes para capturar 3 notas e antes era 4
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine("Digite a nota " + i + ":");

            //  nota deve ser convertida para double
            string Nota = Console.ReadLine();
            double nota;

           
            while (!double.TryParse(Nota, out nota))
            {
                Console.WriteLine("Entrada inválida! Digite a nota " + i + ":");
                Nota = Console.ReadLine();
            }

            //  soma de valores 
            soma += nota;
        }

        //  média deve ser calculada dividindo a soma por 3 (não por 2)
        double media = soma / 3;

       
        Console.WriteLine("A média do estudante " + nome + " é " + media);
    }
}
