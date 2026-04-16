using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carro
{
    internal class Carro
    {
      
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public bool Ligado { get; private set; }
        public int VelocidadeAtual { get; private set; }


        public Carro(string modelo, int ano)
        {
            Modelo = modelo;
            Ano = ano;
            Ligado = false;
            VelocidadeAtual = 0;
        }

      
        public void Ligar()
        {
            Ligado = true;
            Console.WriteLine("Carro ligado.");
        }

        public void Desligar()
        {
            Ligado = false;
            VelocidadeAtual = 0;
            Console.WriteLine("Carro desligado.");
        }


        public void Acelerar(int incremento)
        {
            if (Ligado)
            {
                VelocidadeAtual += incremento;
                Console.WriteLine($"Acelerando... Velocidade atual: {VelocidadeAtual} km/h");
            }
            else
            {
                Console.WriteLine("Não é possível acelerar. O carro está desligado.");
            }
        }

        public void Frear(int decremento)
        {
            VelocidadeAtual -= decremento;
            if (VelocidadeAtual < 0)
                VelocidadeAtual = 0;

            Console.WriteLine($"Freando... Velocidade atual: {VelocidadeAtual} km/h");
        }

        public void MostrarStatus()
        {
            Console.WriteLine("\n--- Status do Carro ---");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Ano: {Ano}");
            Console.WriteLine($"Ligado: {Ligado}");
            Console.WriteLine($"Velocidade Atual: {VelocidadeAtual} km/h");
        }
    }
}
