using System.Windows;
using System.Windows.Input;

namespace Ejercicio4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("¡Has hecho clic en el botón!");
        }
    }
}
