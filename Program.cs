using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Carro carro = new Carro("Fusca", 1990);

            
            carro.Ligar();
            carro.Acelerar(80);  
            carro.Frear(30);     
            carro.Desligar();

            carro.MostrarStatus();
        }
    }
}
