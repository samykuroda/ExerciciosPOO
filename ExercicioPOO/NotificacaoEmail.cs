using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPOO
{
    internal class NotificacaoEmail : Notificacao
    {
        public override string Formatar(string texto)
        {
            return $"Assunto: Aviso | {base.Formatar(texto)}";
        }
    }
}
