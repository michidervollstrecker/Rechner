using System.Numerics;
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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
     
        
        private void TB1_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void B1_Click(object sender, RoutedEventArgs e)
        {

           double W1 = Convert.ToInt32(TB1.Text);
            
            double W2 = Convert.ToInt32(TB3.Text);

            if (RB1.IsChecked == true)
            {
                double ergebnis = W1 + W2;
                MessageBox.Show("Das Ergebnis aus " + W1 + " Plus " + W2 + " ist " + Convert.ToString(ergebnis));
            }
            if (RB2.IsChecked == true)
            {
                double ergebnis = W1 - W2;
                MessageBox.Show("Das Ergebnis aus " + W1+" Minus "+W2+" ist " + Convert.ToString(ergebnis));
            }
            if (RB3.IsChecked == true)
            {
                double ergebnis = W1 * W2;
                MessageBox.Show("Das Ergebnis aus " + W1 + " Mal " + W2 + " ist " + Convert.ToString(ergebnis));
            }
            if (RB4.IsChecked == true)
            {
                Double ergebnis = W1 / W2;
                MessageBox.Show("Das Ergebnis aus " + W1 + " Teilen " + W2 + " ist " + Convert.ToString(ergebnis));
            }
            if (RB5.IsChecked == true)
            {
                Double ergebnis = Math.Pow(W1, W2);
                MessageBox.Show("Das Ergebnis aus " + W1 + " Potenz " + W2 + " ist " + Convert.ToString(ergebnis));
            }
            if (RB6.IsChecked == true)
            {
                Double ergebnis = Math.Sqrt(W1);
                MessageBox.Show("Das Ergebnis aus " + W1 + " Wurzel " + W2 + " ist " + Convert.ToString(ergebnis));
                Double ergebnis2 = Math.Sqrt(W2);
                MessageBox.Show("Zweite Wurzel ist $W2 " + ergebnis2);
            }

        }

        private void RB1_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "+";
        }

        private void RB2_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "-";
        }

        private void RB3_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "*";
        }

        private void RB4_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "/";
        }

        private void TB3_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void RB5_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "²";
        }

        private void RB6_Checked(object sender, RoutedEventArgs e)
        {
            op.Content = "_";
        }
    }
}