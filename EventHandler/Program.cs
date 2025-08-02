using System;

namespace eventos
{
    //Definicion del publicador

    public class Notificador
    {
        public event EventHandler EventoNotificacion;

        public void LanzarEvento()
        {
            Console.WriteLine("Notificador: Se lanza el evento. ");
            EventoNotificacion?.Invoke(this, EventArgs.Empty);
        }
    }

    //Clase suscriptora
    public class UsuarioCorreo
    {
        public void EnviarCorreo(object sender, EventArgs e)
        {
            Console.WriteLine("UsuarioCorreo: Enviando email");
        }
    }

    public class UsuarioSMS
    {
        public void EnviarSMS(object sender, EventArgs e)
        {
            Console.WriteLine("UsuarioSMS: Enviando mensaje de texto");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var notificador = new Notificador();
            var usuariocorreo = new UsuarioCorreo();
            var usuariosms = new UsuarioSMS();

            //suscribimos los manejadores al evento
            notificador.EventoNotificacion += usuariocorreo.EnviarCorreo;
            notificador.EventoNotificacion += usuariosms.EnviarSMS;

            notificador.LanzarEvento();
            Console.ReadLine();

        }
        
          
    }
}
