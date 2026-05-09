using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO2
{
    public class Cachorro : Animal
    {
        public override void Comer()
        {
            Console.WriteLine("Comeu biscoito!!");
        }
        public override void emitirSom()
        {
            Console.WriteLine("Au Au!! 🐶");            
        }
    }
}