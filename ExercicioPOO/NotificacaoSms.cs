using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class NotificacaoSms : Notificacao
    {
        public override string Formatar(string texto)
        {
            if (texto.Length > 20)  //.Length serve para ver o tam da string
            {
                string substring = texto.Substring(0, 20);
                return $"{substring}...";
            }
            return texto;
        }
    }
}
