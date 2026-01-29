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

namespace WpfRGB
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
        private void sliChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Szinez();
        }

        private void txt_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox)
            {
                TextBox txt = sender as TextBox;
                try
                {
                   double ujErtek = Convert.ToDouble(txt.Text);
                    switch (txt.Name)
                    {
                        case "txtRed":
                            sliRed.Value = ujErtek;
                            break;
                        case "txtGreen":
                            sliGreen.Value = ujErtek;
                            break;
                        case "txtBlue":
                            sliBlue.Value = ujErtek;
                            break;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Hibás számformátum!");
                    txt.Text = "0";
                    Szinez();
                }
            }
        }

        private void Szinez()
        {
            byte red = (byte)sliRed.Value;
            txtRed.Text = red.ToString();

            byte green = (byte)sliGreen.Value;
            txtGreen.Text = green.ToString();

            byte blue = (byte)sliBlue.Value;
            txtBlue.Text = blue.ToString();

            var ujSzin = new SolidColorBrush(Color.FromRgb(red, green, blue));

            ellipseSample.Fill = ujSzin;
        }

        private void ellipseSample_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            byte red = (byte)sliRed.Value;
            txtRed.Text = red.ToString();

            byte green = (byte)sliGreen.Value;
            txtGreen.Text = green.ToString();

            byte blue = (byte)sliBlue.Value;
            txtBlue.Text = blue.ToString();

            string szinFuggveny = $"RGB({red},{green},{blue})";

            lbSzinek.Items.Add(szinFuggveny);
        }

        private void lbSzinek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzinek.SelectedIndex == -1)
            {
                return;
            }

            string szinFuggveny = lbSzinek.Items[lbSzinek.SelectedIndex].ToString();
            szinFuggveny=szinFuggveny.Substring(4, szinFuggveny.Length - 5);

            var szinMezok = szinFuggveny.Split(",");
            sliRed.Value = Double.Parse(szinMezok[0]);
            sliGreen.Value = Double.Parse(szinMezok[1]);
            sliBlue.Value = Double.Parse(szinMezok[2]);


        }
    }
}