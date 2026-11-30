using System.Windows;
using System.Windows.Threading;

namespace Ejercicio7ManejadorGlobal
{
    public partial class App : Application
    {
        // Captura cualquier excepción no controlada de toda la aplicación
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show("Se ha capturado una excepción no controlada:\n" + e.Exception.Message,
                            "Error global",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

            e.Handled = true;   // evita que la aplicación se cierre
        }
    }
}
