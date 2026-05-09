using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO2
{
    public class Gato : Animal
    {
        public override void Comer()
        {
            Console.WriteLine("Comeu sachê (Whiskas)!!");            ;
        }
        public override void emitirSom()
        {
            Console.WriteLine("Miauuuu!! 🐱");            
        }
    }
}