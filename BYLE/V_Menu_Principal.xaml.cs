using BYLE.MP_Paginas;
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

namespace BYLE
{
    /// <summary>
    /// Lógica de interacción para V_Menu_Principal.xaml
    /// </summary>
    public partial class V_Menu_Principal : Window
    {
        public V_Menu_Principal()
        {
            InitializeComponent();
            MainFrame.Navigate(new P_Inicio());
        }
        private void RBInicio_Checked(object sender, RoutedEventArgs e)
        {
            if (RBInicio.IsChecked == true)
            {
                MainFrame.Navigate(new P_Inicio());
            }
        }
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (RBRegistro.IsChecked == true)
            {
                MainFrame.Navigate(new P_registro());
            }
        }

        private void RBVerificacion_Checked(object sender, RoutedEventArgs e)
        {
            if (RBVerificacion.IsChecked == true)
            {
                MainFrame.Navigate(new P_Verificacion());
            }
        }

        private void RBDatosEconomicos_Checked(object sender, RoutedEventArgs e)
        {
            if (RBDatosEconomicos.IsChecked == true)
            {
                MainFrame.Navigate(new P_Datos_Economicos());
            }
        }

        private void RBSoporte_Checked(object sender, RoutedEventArgs e)
        {
            if (RBSoporte.IsChecked == true)
            {
                MainFrame.Navigate(new P_Soporte());
            }
        }

        private void RBConfiguracion_Checked(object sender, RoutedEventArgs e)
        {
            if (RBConfiguracion.IsChecked == true)
            {
                MainFrame.Navigate(new P_Configuracion());
            }
        }
    }
}
