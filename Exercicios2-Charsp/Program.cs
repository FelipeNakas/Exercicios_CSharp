namespace Exercicios2_Charsp;

class Program
{
    static void Main(string[] args)
    {
        // // Atividade 1 - Fácil
        // Console.WriteLine("Digite a temperatura: ");
        // double temperatura = double.Parse(Console.ReadLine());

        // Console.WriteLine(temperatura <= 15 ? "Frio" : "Agradável/Quente");

        // // Atividade 2 - Fácil
        // Console.WriteLine("Digite um número: ");
        // int num = int.Parse(Console.ReadLine());

        // if (num < 100)
        // {
        //     Console.WriteLine("Menor que 100");
        // }
        // else if (num > 100)
        // {
        //     Console.WriteLine("Maior que 100");
        // }
        // else
        // {
        //     Console.WriteLine("Igual a 100");
        // }
        
        // // Atividade 3 - Fácil
        // Console.Write("Digite a senha: ");
        // string senha = Console.ReadLine();

        // Console.WriteLine(senha == "123" ? "Acesso liberado" : "Acesso negado");

        //  // Atividade 4 - Fácil
        // Console.WriteLine("Digite um número: ");
        // int num = int.Parse(Console.ReadLine());

        // Console.WriteLine(num < 0 ? "Número inválido" : "Número válido");

        // // Atividade 5 - Fácil
        // Console.WriteLine("Digite sua idade: ");
        // int idade = int.Parse(Console.ReadLine());

        // Console.WriteLine(idade <= 16 ? "Cadastro não permitido" : "Cadastro permitido");

        // // Atividade 6 - Fácil
        // Console.WriteLine("Digite um número: ");
        // int opcao = int.Parse(Console.ReadLine());

        // switch (opcao)
        // {
        //     case 1:
        //         Console.WriteLine("Manhã");
        //         break;
        //     case 2:
        //         Console.WriteLine("Tarde");
        //         break;
        //     case 3:
        //         Console.WriteLine("Noite");
        //         break;
        //     default:
        //         Console.WriteLine("Inválido!");
        //         break;
        // }

        // // Atividade 7 - Fácil
        // Console.WriteLine("Digite um número: ");
        // int escolha = int.Parse(Console.ReadLine());

        // switch (escolha)
        // {
        //     case 1:
        //         Console.WriteLine("Novo jogo");
        //         break;
        //     case 2:
        //         Console.WriteLine("Carregar jogo");
        //         break;
        //     case 3:
        //         Console.WriteLine("Sair");
        //         break;
        //     default:
        //         Console.WriteLine("Inválido!");
        //         break;
        // }

        // // Atividade 1 - Médio
        // Console.WriteLine("Digite sua idade: ");
        // int idade = int.Parse(Console.ReadLine());

        // Console.WriteLine(idade <= 12 ? "Criança" : (idade <= 17 ? "Adolescente" : "Adulto"));

        // // Atividade 2 - Médio
        // Console.WriteLine("Digite o primeiro número: ");
        // int n1 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o segundo número: ");
        // int n2 = int.Parse(Console.ReadLine());

        // Console.WriteLine(n1>n2 ? "O pirmeiro número é maior" : (n2>n1 ? "O segundo número é maior" : "Os números são iguais"));

        // // Atividade 3 - Médio
        // Console.WriteLine("Digite sua idade: ");
        // int idade = int.Parse(Console.ReadLine());

        // Console.WriteLine("Você possui ingresso?");
        // string ingresso = Console.ReadLine().ToLower();

        // if (idade >= 18 && ingresso == "sim")
        // {
        //     Console.WriteLine("Acesso liberado");
        // }
        // else
        // {
        //     Console.WriteLine("Acesso negado");
        // }

        // // Atividade 4 - Médio
        // Console.WriteLine("Digite um número: ");
        // int num = int.Parse(Console.ReadLine());

        // Console.WriteLine(num <= 10 && num >=0 ? "Número inválido" : "Número válido");

        // // Atividade 5 - Médio
        // Console.WriteLine("Digite sua idade: ");
        // int idade = int.Parse(Console.ReadLine());

        // Console.WriteLine(idade < 18 ? "Sem desconto" : (idade >= 60 ? "20% de desconto" : "10% de desconto"));

        // // Atividade 6 - Médio
        // Console.WriteLine("Digite o valor do produto: ");
        // decimal valor = decimal.Parse(Console.ReadLine());

        // Console.WriteLine(valor >= 200m ? "15% de desconto" : (valor < 200m ? "5% de desconto" : "Sem desconto"));

        // // Atividade 7 - Médio
        // Console.WriteLine("Digite o primeiro número: ");
        // int n1  = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o segundo número: ");
        // int n2 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Escolha uma opereção + (1), - (2), * (3) e / (4)");
        // int operacao = int.Parse(Console.ReadLine());

        // switch (operacao)
        // {
        //     case 1:
        //         Console.WriteLine("Resultado: " + (n1 + n2));
        //         break;
        //     case 2:
        //         Console.WriteLine("Resultado: " + (n1 - n2));
        //         break;
        //     case 3: 
        //         Console.WriteLine("Resultado: " + (n1 * n2));
        //         break;
        //     case 4: 
        //         Console.WriteLine("Resultado: " + (n1 / n2));
        //         break;
        //     default:
        //         Console.WriteLine("Operação inválida!");
        //         break;
        // }

        // // Atividade 8 - Médio
        // Console.WriteLine("Digite um número: ");
        // int dia = int.Parse(Console.ReadLine());

        // Console.WriteLine(dia == 1 || dia == 7 ? "Fim de semana" : (dia <= 6 && dia >= 2 ? "Dia útil" : "Número inválido"));

        // // Atividade 9 - Médio
        // Console.WriteLine("Qual é o seu plano? (B = Básico), (I = Intermediário), (P = Premium): ");
        // string plano = Console.ReadLine().ToUpper();

        // switch (plano)
        // {
        //     case "B":
        //         Console.WriteLine("Seu plano tem 10MB");
        //         break;
        //     case "I": 
        //         Console.WriteLine("Seu plano tem 50MB");
        //         break;
        //     case "P":
        //         Console.WriteLine("Seu plano tem 100MB");
        //         break;
        //     default:
        //         Console.WriteLine("Inválido!");
        //         break;
        // }

        // // Atividade 1 - Dificil
        // Console.WriteLine("Digite sua nota: ");
        // double nota = double.Parse(Console.ReadLine());

        // Console.WriteLine(nota >= 7 && nota <= 10 ? "Aprovado" : (nota >= 5 && nota < 7 ? "Recuperação" : (nota < 5 && nota >= 0 ? "Reprovado" : "Inválido!")));

        // // Atividade 2 - Dificil
        // Console.WriteLine("Digite o primeiro número: ");
        // int n1 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o segundo número: ");
        // int n2 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o terceiro número: ");
        // int n3 = int.Parse(Console.ReadLine());

        // Console.WriteLine(n1 > 0 && n2 > 0 && n3 > 0 ? "Pode formar um triângulo" : "Inválido!");

        // // Atividade 3 - Dificil
        // Console.WriteLine("Digite o primeiro número: ");
        // int n1 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o segundo número: ");
        // int n2 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Escolha um operador + (1), - (2), * (3) e / (4) ");
        // int operacao = int.Parse(Console.ReadLine());

        // if (operacao == 1)
        // {
        //     Console.WriteLine("Resultado: " + (n1 + n2));
        // }
        // else if (operacao == 2)
        // {
        //     Console.WriteLine("Resultado: " + (n1 - n2));
        // }
        // else if (operacao == 3)
        // {
        //     Console.WriteLine("Resultado: " + (n1 * n2));
        // }
        // else if (operacao == 4)
        // {
        //     Console.WriteLine("Resultado: " + (n1 / n2));
        // }
        // else
        // {
        //     Console.WriteLine("Inválido");
        // }

        // // Atividade 4 - Dificil
        // Console.Write("Usuário: ");
        // string usuario = Console.ReadLine();

        // Console.Write("Senha: ");
        // string senha = Console.ReadLine();

        // Console.WriteLine(usuario == "Berreco" && senha == "França" ? "Acesso Liberado" : "Acesso Negado" );

        // // Atividade 5 - Dificil
        // Console.WriteLine("Digite um número: ");
        // int num = int.Parse(Console.ReadLine());

        // Console.WriteLine(num > 0 ? "Positivo" : (num < 0 ? "Negativo" : "Zero"));

        // //  Atividade 6 - Dificil
        // Console.WriteLine("Digite o primeiro número: ");
        // int n1  = int.Parse(Console.ReadLine());

        // Console.WriteLine("Digite o segundo número: ");
        // int n2 = int.Parse(Console.ReadLine());

        // Console.WriteLine("Escolha uma opereção + (1), - (2), * (3) e / (4)");
        // int operacao = int.Parse(Console.ReadLine());

        // switch (operacao)
        // {
        //     case 1:
        //         Console.WriteLine("Resultado: " + (n1 + n2));
        //         break;
        //     case 2:
        //         Console.WriteLine("Resultado: " + (n1 - n2));
        //         break;
        //     case 3: 
        //         Console.WriteLine("Resultado: " + (n1 * n2));
        //         break;
        // }
        // if (operacao == 4)
        // {
        //     if (n2 == 0)
        //         Console.WriteLine("Erro! Divisão por 0");

        //     else
        //         Console.WriteLine("Resultado: " + (n1 / n2));
        // }

        //  // Atividade 7 - Dificil
        // Console.WriteLine("Qual a sua bebida? Água (1), Refrigerante (2), Suco (3)");
        // int bebida = int.Parse(Console.ReadLine());

        // switch (bebida)
        // {
        //     case 1:
        //         Console.WriteLine("Água R$4,00");
        //         break;
        //     case 2:
        //         Console.WriteLine("Refrigerante R$7,00");
        //         break;
        //     case 3:
        //         Console.WriteLine("Suco R$9,00");
        //         break;
        //     default:
        //         Console.WriteLine("Bebida inválida!");
        //         break;
        // }
    }
}
