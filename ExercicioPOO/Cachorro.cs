using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class Cachorro : Animal
    {
        public string Raca { get; set; }

        public Cachorro(string nome, string raca) : base(nome)
        {
            this.Raca = raca;
        }

        public void Latir()
        {
            Console.WriteLine("AU, AU, AU,AU!");
        }
    }
}
