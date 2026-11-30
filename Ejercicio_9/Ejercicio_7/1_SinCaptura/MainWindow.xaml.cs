using System.Windows;

namespace Ejercicio7SinCaptura
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[3];   // posiciones válidas: 0, 1 y 2
            numeros[5] = 10;              // IndexOutOfRangeException -> la app se cierra
        }
    }
}
