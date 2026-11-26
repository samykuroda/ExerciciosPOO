using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class Animal
    {
        public string Nome { get; set; }

        public Animal(string nome)
        {
            this.Nome = nome;
        }

        public void Apresentar()
        {
            Console.WriteLine($"Eu sou o {Nome} ");
        }

    }
}
