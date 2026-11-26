using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class MotorCombustao : Motor
    {
        public override void Ligar()
        {
            Ligado = true;
            Console.WriteLine("Vruum! O motor a combustão ligou.");
        }
    }
}
