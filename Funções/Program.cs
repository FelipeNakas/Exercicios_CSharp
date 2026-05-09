namespace Funções;

class Program
{
    static void Main(string[] args)
    {
        // // valor -> absoluto -> se tiver um valor negativo, transforme em positivo
        // int valor = Math.Abs (-10); // 10
        // Console.WriteLine(valor);

        // // potência
        // double potencia = Math.Pow(2,3); // elevado
        // Console.WriteLine(potencia);

        // // raiz quadrada
        // double raiz = Math.Sqrt(25);
        // Console.WriteLine(raiz);

        // // Random (Gerar numeros aleatórios)
        // Random random = new Random(); // Cria o gerador de números aleatórios
        // int numero = random.Next(1, 101); // Gera numeros entre 1 e 100
        // // int numero = random.Next(101); // Gera os números começando com 0

        // Console.WriteLine(numero);

        // // Funções para string
        // // Tamanho da string
        // string texto = "CSharp";
        // int tamanho = texto.Length;

        // Console.WriteLine(tamanho);

        // // Trocando um elemento por outro
        // string frase = "Olá mundo";
        // frase = frase.Replace("mundo", "C#");

        // Console.WriteLine(frase);

        // // Verificação do elemento
        // string frase = "Estou aprendendo C#";

        // if(frase.Contains("C#"))
        // {
        //     Console.WriteLine("A frase contém C#");
        // }
        
        // bool existe = frase.Contains("C#");
        // Console.WriteLine(existe);

        // // Ordenando valores
        // int [] numeros = {1, 2, 4, 12, 8};
        // Array.Sort(numeros); 
        // Console.WriteLine(string.Join(", ", numeros));

        // // Inverter valores
        // Array.Reverse(numeros);
        // Console.WriteLine(string.Join(", ", numeros));

        // Simular valores em array
        // string[] nomes = {"Ana", "Bruno", "Rony"};

        // string novoNome = "Pudra";

        // string[] novoArray = new string[nomes.Length + 1];
        // for (int i = 0; i < nomes.Length; i ++)
        // {
        //     novoArray[i] = nomes [i];
        // }

        // novoArray[novoArray.Length - 1] = novoNome;
        // nomes = novoArray;

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // // Adicionando valores com List
        // List<string> nomes = new List<string>();

        // nomes.Add("Ana");
        // nomes.Add("Bruno");
        // nomes.Add("Gnas");
        // nomes.Add("Berreco");

        // // Removendo nomes da lista (remove)
        // nomes.Remove("Bruno");

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // // acessar pela posição (indice)
        // Console.WriteLine(nomes[0]); // Ana

        // // tamanho da lista
        // Console.WriteLine(nomes.Count);

        // if (nomes.Contains("Ana"))
        // {
        //     Console.WriteLine("Nome encontrado");
        // }

        // // Inserindo nome em posição especifica
        // nomes.Insert(2, "Paula"); 

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // // Removendo nome em posições especificas
        // nomes.RemoveAt(2);

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // // Limpando a lista
        // nomes.Clear();

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // // Sisteminha: Removendo item digitado
        // List<string> produtos = new List<string>();

        // produtos.Add("Mouse");
        // produtos.Add("Monitor");
        // produtos.Add("Teclado");

        // Console.Write("Digite o produto que deseja remover: ");
        // string remover = Console.ReadLine();

        // if (produtos.Contains(remover))
        // {
        //     produtos.Remove(remover); // vai remover o poduto

        //     foreach (string produto in produtos)
        //     {
        //         Console.WriteLine(produto);
        //     }

        // }
        // else
        // {
        //     Console.WriteLine("Produto digitado não existe na lista");
        // }

        // // Atividade - Menu
        // List<string> tarefas = new List<string>();
        // int escolha;

        // tarefas.Add("Arrumar a casa");        
        // tarefas.Add("Estudar C#");        
        // tarefas.Add("Fazer o alomoço");       

        // do
        // {
        //     Console.WriteLine("BEM VINDO AO MENU DE TAREFAS!");
        //     Console.WriteLine("[1] Adicionar tarefa");
        //     Console.WriteLine("[2] Listar tarefa");
        //     Console.WriteLine("[3] Remover tarefa");
        //     Console.WriteLine("[0] Sair");       
        //     escolha = int.Parse(Console.ReadLine());

        //     switch (escolha)
        //     {
        //         case 1:
        //             Console.WriteLine("Digite a tarefa que você deseja adicionar: ");
        //             tarefas.Add(Console.ReadLine());
        //             break;
        //         case 2:
        //             foreach (string tarefa in tarefas)
        //             {
        //                 Console.WriteLine(tarefa);
        //             }
        //             break;
        //         case 3:
        //             Console.WriteLine("Digite a tarefa que você deseja remover: ");
        //             tarefas.Remove(Console.ReadLine());0
        //             break;
        //         case 0:
        //             Console.WriteLine("Programa encerrado.");
        //             break;
        //         default:
        //             Console.WriteLine("Opção inválida");
        //             break;
        //     }

        // }
        // while(escolha!= 0 ); 

        // // Atividade - Menu (DAVIZEIRAS VERSION)
        // int opcao = 0;
        // List<string> tarefas = new List<string>();

        // do
        // {
        //     Console.WriteLine("BEM-VINDO A LISTA DE TAREFAS!");
        //     Console.WriteLine("[1] - Adicionar tarefa");
        //     Console.WriteLine("[2] - Listar tarefas");
        //     Console.WriteLine("[3] - Remover tarefa");
        //     Console.WriteLine("[0] - Sair");
        //     Console.Write("SELECIONE UMA OPÇÃO: ");
        //     opcao = int.Parse(Console.ReadLine());

        //     switch(opcao)
        //     {
        //         case 1:
        //             Console.Write("Digite a tarefa que você deseja adicionar: ");
        //             string novaTarefa = Console.ReadLine();
        //             tarefas.Add(novaTarefa);
        //             break;
                
        //         case 2:
        //             if(tarefas.Count > 0)
        //             {
        //                 foreach(string tarefa in tarefas)
        //                 {
        //                     Console.WriteLine(tarefa);
        //                 }
        //             }
        //             else
        //             {
        //                 Console.WriteLine("Lista vazia.");
        //             }
        //             break;

        //         case 3:
        //             Console.Write("Digite o produto para remover: ");
        //             string remover = Console.ReadLine();

        //             if(tarefas.Contains(remover))
        //             {
        //                 // Vai remover o produto
        //                 tarefas.Remove(remover);
        //                 Console.WriteLine("Tarefa removida: " + remover);
        //             }
        //             else
        //             {
        //                 Console.WriteLine("Tarefa digitada não existe na lista.");
        //             }
        //             break;
        //     }
        // } 
        // while(opcao != 0);

        // // Atividade 1
        // Console.WriteLine("Digite uma palavra: ");
        // string palavra = Console.ReadLine();

        // int contador = 0;

        // for (int i = 0; i < palavra.Length; i ++)
        // {
        //     if (palavra[i] == 'A' || palavra[i] == 'a')
        //     {
        //         contador ++;
        //     }
        // }
        // if (contador == 0)
        // {
        //     Console.WriteLine("Está palavra não possui [A]");
        // }
        // else
        // {
        //     Console.WriteLine("A quantidade de letras [A]: " + contador);
        // }

        // // Atividade 2
        // string[] nomes = {"Ana", "Bruno", "Carlos", "Duda"};

        // Array.Reverse(nomes);
        // Console.WriteLine(string.Join(", ", nomes));

        // // Atividade 3
        // Console.WriteLine("Digite uma palavra: ");
        // string palavra = Console.ReadLine();

        // Console.WriteLine("Digite um número: ");
        // int numero = int.Parse(Console.ReadLine());

        // int cont = 0;

        // for (int i = 0; i < numero; i ++);
        // {
        //     numero = cont;
        //     cont ++;
        // }
    }
}
