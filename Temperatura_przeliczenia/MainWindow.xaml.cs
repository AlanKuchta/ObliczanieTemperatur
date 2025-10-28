using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Temperatura_przeliczenia
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Wynik.Text = string.Empty;
        }

        private void NaCelsjusze_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(Temperatura.Text, out double fahrenheit))
            {
                double celsjusz = (fahrenheit - 32) * 5 / 9;
                Wynik.Text = $"Wynik:{celsjusz} stopni";
            }
            else
            {
                MessageBox.Show("Wpisz normalna liczbe");
            }
        }

        private void NaFarenheity_Click(object sender, RoutedEventArgs e)
        {
            if(double.TryParse(Temperatura.Text, out double celsjusz))
            {
                double fahrenheit = celsjusz * 9 / 5 + 32;
                Wynik.Text = $"Wynik:{fahrenheit} stopni";
            }
            else
            {
                MessageBox.Show("Wpisz normalna liczbe");
            }
        }
    }
}