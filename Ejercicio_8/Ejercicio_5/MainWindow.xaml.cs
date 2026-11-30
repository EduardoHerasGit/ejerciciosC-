using System.Windows;
using System.Windows.Input;

namespace Ejercicio5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            txtMensaje.Text = "Evento Button.Click - Un evento de acción directa";
        }

        private void Button2_MouseEnter(object sender, MouseEventArgs e)
        {
            txtMensaje.Text = "Evento MouseEnter - Detecta cuando el ratón entra en el botón";
        }

        private void Button3_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            txtMensaje.Text = "Evento Button_MouseRightButtonDow - Un evento de clic específico con el botón derecho";
        }
    }
}
