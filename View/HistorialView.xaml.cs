using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Retinox.View
{
    /// <summary>
    /// Lógica de interacción para HistorialView.xaml
    /// </summary>
    public partial class HistorialView : Window
    {
        public HistorialView()
        {
            InitializeComponent();
            lstHistorial.Items.Add("Análisis --- 25/01/2026");
            lstHistorial.Items.Add("Análisis --- 24/01/2026");
            lstHistorial.Items.Add("Análisis --- 23/01/2026");
        }
        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void btnAyuda_Click(object sender, RoutedEventArgs e)
        {
            var infoView = new InfoView();
            infoView.Show();
        }

        private void btnAtras_Click(object sender, RoutedEventArgs e)
        {
            var inicioView = new InicioView();
            inicioView.Show();
            Close();
        }
    }
}
