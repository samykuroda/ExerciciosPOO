using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class MotorEletrico : Motor
    {
        public override void Ligar()
        {
            Ligado = true;
            Console.WriteLine("Silêncio... o motor elétrico ligou.");
        }
    }
}
