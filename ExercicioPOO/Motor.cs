using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    abstract class Motor
    {
        public bool Ligado { get; set; }

        public abstract void Ligar();

    }
}
