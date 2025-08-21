
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Boletim2(string Boletim)
    {
        Console.WriteLine(Boletim);
    }


    public static void Main(string[] args)
    {

        Boletim2("Boletim Escolar");

        string nomeAluno;
        int serie;
        string materia;
        int notaAluno = 0;
        int notaTotal;

        List<string> Aluno = new List<string>
        {
            "Natanael",
            "Camilly",
            "Bianca",
            "Daniel",
            "Leonardo",
            "Natielem",
            "Jhonatan",
            "Luiz",
            "Breno",
            "Júlio",
            "Otávio",
            "João",
            "João Pedro",
            "Luan",
            "Fábio"

        };
        Console.WriteLine("\nAlunos:");
        int contadoraluno = 1;
        foreach (string Al in Aluno)
        {
            Console.WriteLine($"{contadoraluno} - {Al}");
            contadoraluno++;
        }
        Console.WriteLine("SELECIONE O ALUNO:");
        int selecioAluno = int.Parse(Console.ReadLine());
        nomeAluno = Aluno[selecioAluno -1];


        List<string> Serie = new List<string>
        {
          "1º Ano Ensino Médio",
          "2º Ano Ensino Médio",
          "3º Ano Ensino Médio"

        };
        Console.WriteLine("\nSÉRIE DO ALUNO:");
        int contadorserie = 1;
        foreach(string s in Serie)
        {
            Console.WriteLine($"{contadorserie} - {s}");
            contadorserie++;

        }
        Console.WriteLine("SELECIONE A SERIE");
        int selecionarSerie = int.Parse(Console.ReadLine());


        List<string> nota = new List<string>
        {
         "1","2","3","4","5","6","7","8","9","10"
        };
        Console.WriteLine("\nNOTAS:");
        int contadornota = 1;
        foreach (string n in nota)
        {
            Console.WriteLine($" {contadornota} - {n}");
            contadornota++;
        }
        Console.WriteLine("SELECIONE A NOTA DO ALUNO:");
        int selecionarnota = int.Parse(Console.ReadLine());
        notaAluno = int.Parse(nota[selecionarnota - 1]);
        {

           
  
        Console.WriteLine("------Boletim2-------");
        Console.WriteLine($"Aluno: {nomeAluno}");
        Console.WriteLine($"Série: {Serie[selecionarSerie - 1]}");
        Console.WriteLine($"Nota: {notaAluno}");


            if (notaAluno < 5)
            {
                Console.WriteLine("Aluno Reprovado");
            }
            else if (notaAluno >= 5)
                Console.WriteLine("Aluno Aprovado");
        }

    }
}


     
        

       

    