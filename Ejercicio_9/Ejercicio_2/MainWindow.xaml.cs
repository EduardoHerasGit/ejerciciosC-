using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ejercicio2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1) Los tres TextBlock
            var verde = new TextBlock { Text = "Verde ", Foreground = Brushes.Green };
            var azul = new TextBlock { Text = "Azul ", Foreground = Brushes.Blue };
            var sinFormato = new TextBlock { Text = "Sin formato" };

            // 2) El WrapPanel que los contiene
            var wrapPanel = new WrapPanel();
            wrapPanel.Children.Add(verde);
            wrapPanel.Children.Add(azul);
            wrapPanel.Children.Add(sinFormato);

            // 3) El botón: letra en negrita y el WrapPanel como contenido
            var boton = new Button
            {
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(15, 8, 15, 8),
                Content = wrapPanel
            };

            // 4) El Grid que contiene el botón, y se lo asignamos a la ventana
            var grid = new Grid();
            grid.Children.Add(boton);
            Content = grid;
        }
    }
}
