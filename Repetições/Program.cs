namespace Repetições;

class Program
{
    static void Main(string[] args)
    {
        /*
            for -> usado para quando você sabe quantas vezes vai repetir

            while -> usado para quando você não sabe quantas vezes vai repetir, 
            e a repetição acontece quando uma condição for verdadeira

            do/while -> é parecido com while, mas a diferença é que mesmo que 
            a condição seja falsa, ele executa pelo menos uma vez: "faz primeiro 
            depois pergunta"

            foreach -> usado para percorrer listas
        */

        // // Exemplo FOR

        // 1º: int i = 1 -> inicializador, valor inicial
        // 2º: i <= 5 -> condição, se for verdadeiro, continua executando
        // 3º: i ++ -> iterador, acrescenta um valor a mais dentro do i
        //                          (i = i + 1)

        // for (int i = 1; i <= 5; i++)
        // {
        //     Console.WriteLine(i);
        // }

        // int soma = 0;
        // for (int i = 1; i <= 10; i ++)
        // {
        //     soma = soma + i;
        //     // soma += 1;
        //     Console.WriteLine("Soma atual: " + soma);
        // }

        // Console.WriteLine("Soma total: " + soma);

        // // Exemplo WHILE
        // int contador = 1;

        // while(contador <= 5)
        // {
        //     Console.WriteLine(contador);
        //     // contador = contador + 1
        //     contador ++;
        // }

        // Console.WriteLine("contador final: " + contador);

        // int numero = 0;

        // while (numero <= 0)
        // {
        //     Console.WriteLine("Digite um número maior que zero: ");
        //     numero = int.Parse(Console.ReadLine());
        // }

        // Console.WriteLine("Número válido: " + numero);

        // // Exemplo DO/WHILE
        // int numero = 0;

        // do
        // {
        //     Console.Write("Digite um número maior que zero: ");
        //     numero = int.Parse(Console.ReadLine());
        // }
        // while (numero <= 0); // enquanto a condição for verdadeira

        // Console.WriteLine("Número válido: " + numero);

        // // menu
        // int opcao;

        // do
        // {
        //     Console.WriteLine("1 - Continuar");
        //     Console.WriteLine("2 - Sair");
        //     opcao = int.Parse(Console.ReadLine());
        // }
        // while (opcao != 2);
        
        // Console.WriteLine("Programa encerrado");

        // // Exemplo FOREACH
        // string [] nomes = {"Ana", "Carlos", "Maria" };

        // // Para cada nome em nomes
        // foreach (string nome in nomes)
        // {
        //     // imprima o nome
        //     Console.WriteLine(nome);
        // }

        // int[] numeros = { 2, 4, 6, 8};
        // int soma = 0;

        // foreach(int numero in numeros)
        // {
        //     // soma = soma + numero
        //     soma += numero;
        // }

        // Console.WriteLine("Soma: " + soma);

    }
}
