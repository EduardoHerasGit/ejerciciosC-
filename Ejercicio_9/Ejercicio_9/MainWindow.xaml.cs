using System.Windows;

namespace Ejercicio9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Puedes contactarnos en contacto@ejemplo.com");
        }
    }
}
