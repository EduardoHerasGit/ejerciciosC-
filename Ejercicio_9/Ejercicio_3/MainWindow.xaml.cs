using System.Windows;

namespace Ejercicio3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // 1º: se ejecuta el manejador del botón
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Has hecho clic en el botón. Ahora el evento sube al StackPanel.");

            // Si descomentas esta línea, el evento se "para" aquí
            // y el StackPanel NO mostrará su mensaje:
            // e.Handled = true;
        }

        // 2º: el evento burbujea hasta el contenedor (si no se ha puesto Handled = true)
        private void StackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Evento " + e.RoutedEvent.Name + " (Button.Click)\n\n" +
                "Es un evento de tipo bubbling: se lanza en el botón y 'burbujea' " +
                "hacia arriba por el árbol visual (botón -> StackPanel -> ventana). " +
                "Cualquier contenedor puede manejarlo, salvo que alguien ponga e.Handled = true.");
        }
    }
}
