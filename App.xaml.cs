using Retinox.View;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Retinox
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var inicioView = new InicioView();
            inicioView.Show();
            inicioView.IsVisibleChanged += (s, ev) =>
            {
                if ((inicioView.IsVisible == false) && (inicioView.IsLoaded))
                {
                    var mainView = new MainWindow();
                    mainView.Show();
                    inicioView.Close();
                }
                ;
            };
        }
    }
}
