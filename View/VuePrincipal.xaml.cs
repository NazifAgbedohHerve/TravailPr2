using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TravailPr2.View
{
    /// <summary>
    /// Logique d'interaction pour VuePrincipal.xaml
    /// </summary>
    public partial class VuePrincipal : Window
    {
        public VuePrincipal()
        {
            InitializeComponent();
        }
        private void MenuQuitter_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void MenuHistorique_Click(object sender, RoutedEventArgs e)
        {
            new VueHistorique().ShowDialog();
        }
    }
}
