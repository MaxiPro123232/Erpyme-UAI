using System;
using System.Threading;
using System.Windows.Forms;
using ERPyME.Presentacion.Controles;
using ERPyME.Presentacion.Pantallas;

namespace ERPyME.Presentacion
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Mensajes.Error(null, e.Exception);
            Thread.CurrentThread.CurrentCulture = Estilo.Tema.Cultura;

            bool continuar = true;
            while (continuar)
            {
                using (PantallaLogin login = new PantallaLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }
                PantallaPrincipal principal = new PantallaPrincipal();
                Application.Run(principal);
                continuar = principal.CerroSesion;
                // al cerrar la ventana sin "Cerrar sesión" también se registra la salida (auditoría de sesiones)
                if (!continuar) new ERPyME.Aplicacion.ControladorSeguridad().CerrarSesion();
            }
        }
    }
}
