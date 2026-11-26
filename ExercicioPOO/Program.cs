namespace ExercicioPOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ContaBancaria conta = new ContaBancaria();
            //conta.Depositar(20);
            //Console.WriteLine(conta.Sacar(20));

            //Animal animal = new Animal("Leão");
            //animal.Apresentar();

            //Gato gatinho = new Gato("Mingau","Laranja");
            //gatinho.Apresentar();
            //gatinho.Miar();

            //Cachorro doguinho = new Cachorro("Bisteca", "SRD");
            //doguinho.Apresentar();
            //doguinho.Latir();

            //MotorCombustao fiatUno = new MotorCombustao();
            //fiatUno.Ligar();

            //MotorEletrico byd = new MotorEletrico();
            //byd.Ligar();

            Notificacao notif = new Notificacao();
            //string notifica = notif.Formatar("A prova de C# sera amanha");
            //Console.WriteLine(notifica);

            NotificacaoEmail notifEmail = new NotificacaoEmail();
            //string notificaEmail = notifEmail.Formatar("A prova de C# sera amanha");

            NotificacaoSms notifSms = new NotificacaoSms();
            //string notificaSms = notifSms.Formatar("A prova de C# sera amanha");

            Notificacao[] notificacoes = { notif, notifEmail, notifSms };

            foreach (Notificacao aviso in notificacoes)
            {
                Console.WriteLine(aviso.Formatar("A prova de C# sera amanha"));
            }
        }
    }
}
