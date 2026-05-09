namespace POO2;

class Program
{
    static void Main(string[] args)
    {
        // ContaBancaria conta = new ContaBancaria();
        // conta.Sacar(200);
        // conta.MostrarSaldo(); 

        Cachorro c1 = new Cachorro();
        c1.nome = "Caramelo";
        c1.idade = 19;
        c1.raca = "Indefinida";
        c1.cor = "caramelo";
        c1.emitirSom();
        c1.mostrarDados();

        Console.WriteLine("---------------------------------");

        Gato g1 = new Gato();
        g1.nome = "Flaquito";
        g1.idade = 7;
        g1.raca = "Persa";
        g1.cor = "marrom";
        g1.emitirSom();
        g1.mostrarDados();
    }
}
