using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WPFApp.Localization;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for About.xaml
    /// </summary>
    public partial class About : Window
    {
        
        public About()
        {
            InitializeComponent();
            this.DataContext = this;

            //// Uzmi dimenzije ekrana
            //double screenWidth = SystemParameters.PrimaryScreenWidth;
            //double screenHeight = SystemParameters.PrimaryScreenHeight;

            //// Podesi veličinu prozora na 3/4 ekrana
            //this.Width = screenWidth * 0.5;
            //this.Height = screenHeight * 0.5;

            // Podesi da prozor bude centriran
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
       
    }
    
}
