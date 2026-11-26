using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class ContaBancaria
    {
        private double Saldo { get; set; }

        public void Depositar(double qtd)
        {
            if (qtd > 0)
            {
                Saldo += qtd;
            }
            else
            {
                Console.WriteLine("Valor inválido para depósito!");
            }
            
        }
        public bool Sacar(double qtd)
        {
            return Saldo >= qtd;
        }
    }
}
