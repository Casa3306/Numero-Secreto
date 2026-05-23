using System.ComponentModel.Design;

int numeroSecreto = 20;
int chute = 0;
int tentativas = 0;
while (chute != numeroSecreto && tentativas <= 4)
    {
        Console.WriteLine("digite um numero:");
        chute = int.Parse(Console.ReadLine());
        if (chute == numeroSecreto)
        {
            Console.WriteLine("meus parabens você acertou");
        }
        else if (chute < numeroSecreto)
        {

            Console.WriteLine("o numero secreto é maior do que isso.Tente novamente");
            tentativas++;
            Console.WriteLine("tentativas:" + tentativas);
        }
        else if (chute > numeroSecreto)
        {
            Console.WriteLine("o numero secreto é menor que isso.Tente novamente");
        }
    }
