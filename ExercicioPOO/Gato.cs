using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class Gato : Animal
    {
        public string Pelagem { get; set; }

        public Gato(string nome, string pelagem) : base(nome)
        {
            this.Pelagem = pelagem;
        }

        public void Miar()
        {
            Console.WriteLine("MIAAAAAU!");
        }
    }
}
