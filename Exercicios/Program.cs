namespace Exercicios
{
    public class Program {
    // // EX - 1
        // static void Main()
        // {
        //     int idade = 19;
        //     double altura = 1.78;
        //     char inicial = 'H';
        //     string nome = "Heros de Oliveira Freitas Dinão";
        //     bool ativo = true;

        //     System.Console.WriteLine(idade);
        //     System.Console.WriteLine(altura);
        //     System.Console.WriteLine(inicial);
        //     System.Console.WriteLine(nome);
        //     System.Console.WriteLine(ativo);
        // }
        
    // // EX - 2
        // static void Main()
        // {
        //     System.Console.WriteLine("Digite sua idade: ");
        //     int idade = int.Parse(Console.ReadLine());
        //     System.Console.WriteLine("Muito bem! Agora digite sua altura: ");
        //     double altura = double.Parse(Console.ReadLine());
        //     System.Console.WriteLine("Digite seu nome: ");
        //     string nome = Console.ReadLine();

        //     System.Console.WriteLine($"Idade: {idade} Altura: {altura} Nome: {nome}");
        // }

    // // EX - 3
            // static void Main()
            // {
            //     int a = 10;
            //     int b = 20;
            //     int soma = a + b;

            //     System.Console.WriteLine(soma);
            // }

    // // EX - 4
            // static void Main()
            // {
            //     bool temCarteiraMotorista = true;
            //     System.Console.WriteLine($"Você pode dirigir? {temCarteiraMotorista}");
            // }
    
    // // EX - 5
            // static void Main()
            // {
            //     string nome = "Heros";
            //     int idade = 19;
            //     double altura = 1.78;
            //     bool gostaDeProgramar = true;

            //     System.Console.WriteLine($"Olá, meu nome é {nome}, tenho {idade} anos, {altura} de altura e é {gostaDeProgramar} que gosto de programar");
            // }

    // // EX - 6
            // static void Main()
            // {
            //     int idade = 19;
            //     if (idade >= 18)
            //     {
            //         System.Console.WriteLine("Você é maior de idade!");
            //     }
            //     else
            //     {
            //         System.Console.WriteLine("Você é menor de idade!");
            //     }
            // }

    //  // EX - 7
            // static void Main()
            // {
            //     double numero = 5;
            //     if (numero % 2 == 0)
            //     {
            //         System.Console.WriteLine("O número é par!");
            //     }
            //     else
            //     {
            //         System.Console.WriteLine("O número é ímpar!");
            //     }
            // }

    //  // EX - 8
            // static void Main()
            // {
            //     System.Console.WriteLine("Digite sua nota: ");
            //     double nota = double.Parse(Console.ReadLine());
            //     if(nota >= 6 && nota <= 10)
            //     {
            //         System.Console.WriteLine("Aprovado!");
            //     }
            //     else if (nota < 6)
            //     {
            //         System.Console.WriteLine("Reprovado!");
            //     }
            //     else
            //     {
            //         System.Console.WriteLine("Número inválido");
            //     }
            // }

    //  // EX - 9
            // static void Main()
            // {
            //     System.Console.WriteLine("Digite um número: ");
            //     double numero = double.Parse(Console.ReadLine());
            //     if (numero % 2 == 0)
            //     {
            //         System.Console.WriteLine("Par!");
            //     }
            //     else
            //     {
            //         System.Console.WriteLine("Ímpar!");
            //     }
            // }

    //  // EX - 10
            // static void Main()
            // {
            //     System.Console.WriteLine("Digite sua idade: ");
            //     int idade = int.Parse(Console.ReadLine());
            //     if (idade < 18)
            //     {
            //         System.Console.WriteLine("Você não tem a idade mínima para entrar.");
            //     }
            //     else
            //     {
            //         System.Console.WriteLine("Excelente! Você tem um convite?");
            //         bool temConvite = bool.Parse(Console.ReadLine());
            //         if (temConvite == true)
            //         {
            //             System.Console.WriteLine("Perfeito! Pode entrar.");
            //         }
            //         else
            //         {
            //             System.Console.WriteLine("Você não pode entrar sem um convite.");
            //         }
            //     }
            // }

    //  // EX - 11
            // static void Main()
            // {
            //     for (int i = 0; i < 11; i++)
            //     {
            //         if (i % 2 == 0)
            //         {
            //             System.Console.WriteLine($"{i} é par");
            //         }
            //         else
            //         {
            //             System.Console.WriteLine($"{i} é ímpar");
            //         }
            //     }
            // }

    //  // EX - 12
            // static void Main()
            // {
            //     int contador = 0;
            //     for (int index = 0; index <= 5; index++)
            //     {
            //         System.Console.WriteLine($"Digite o nome {index}: ");
            //         string nome = Console.ReadLine();
            //         if(nome.StartsWith("A"))
            //         {
            //             contador++;
            //         }
            //     }
            //     System.Console.WriteLine($"Temos {contador} nomes começando com a letra A");
            // }

    //  // EX - 13
            // static void Main()
            // {
            //     double nota = 0;
            //     int aprovados = 0;
            //     int reprovados = 0;

            //     for (int index = 0; index < 6; index++)
            //     {
            //         System.Console.WriteLine("Digite sua nota: ");
            //         nota = double.Parse(Console.ReadLine());
            //         if (nota >= 6)
            //         {
            //             aprovados++;
            //         }
            //         else
            //         {
            //             reprovados++;
            //         }
            //     }
            //     System.Console.WriteLine($"A quantidade de aprovados é: {aprovados}");
            //     System.Console.WriteLine($"A quantidade de reprovados é: {reprovados}");
            // }

    //  // EX - 14
            // static void Main()
            // {
            // int qtdGosta = 0;
            // int qtdNaoGosta = 0;

            // for (int index = 0; index < 5; index++)
            // {
            //         System.Console.WriteLine("Você gosta de programação? (true/false)");

            //         string resposta = Console.ReadLine();
            //         bool gosta;

            //         if (bool.TryParse(resposta, out gosta))
            //         {
            //         if (gosta)
            //         {
            //                 qtdGosta++;
            //         }
            //         else
            //         {
            //                 qtdNaoGosta++;
            //         }
            //         }
            //         else
            //         {
            //         System.Console.WriteLine("Entrada inválida, digite 'true' ou 'false'.");
            //         index--; // Repete a pergunta
            //         }
            // }

            // System.Console.WriteLine($"Quantos gostam: {qtdGosta}");
            // System.Console.WriteLine($"Quantos não gostam: {qtdNaoGosta}");
            // }
    //  // EX - 15
            // static void Main()
            // {
            //     for (int i = 0; i < 5; i++)
            //     {
            //         Console.Write($"Digite a {i + 1}ª letra: ");
            //         char letra = char.Parse(Console.ReadLine().ToLower());

            //         if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u')
            //         {
            //             Console.WriteLine($"{letra} é uma vogal.");
            //         }
            //         else
            //         {
            //             Console.WriteLine($"{letra} é uma consoante.");
            //         }
            //     }
            // }
        }
}