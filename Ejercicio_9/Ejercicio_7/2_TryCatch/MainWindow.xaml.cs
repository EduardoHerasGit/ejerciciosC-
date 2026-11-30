using System.Windows;

namespace Ejercicio7TryCatch
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] numeros = new int[3];
                numeros[5] = 10;          // IndexOutOfRangeException
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show("Se ha capturado la excepción:\n" + ex.Message,
                                "Error controlado",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }
    }
}
