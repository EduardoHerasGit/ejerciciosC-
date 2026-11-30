using System.Windows;

namespace Ejercicio7ManejadorGlobal
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[3];
            numeros[5] = 10;              // la captura se hace en App.xaml.cs
        }
    }
}
