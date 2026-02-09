using Microsoft.Win32;
using Orszag;
using System.IO;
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

namespace Orszagok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        List<Orszag> orszagok = new List<Orszag>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnKiiratas_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            try
            {
                if (ofd.ShowDialog() == true)
                {
                    orszagok.Clear();

                    StreamReader sr = new StreamReader(ofd.FileName, Encoding.UTF8);

                    while (!sr.EndOfStream)
                    {
                        string nev = sr.ReadLine();
                        string nepesseg = sr.ReadLine();
                        string kontinens = sr.ReadLine();

                        if (nev == null || nepesseg == null || kontinens == null)
                            break;

                        orszagok.Add(new Orszag(
                            nev,
                            int.Parse(nepesseg) * 1000,
                            kontinens
                        ));
                    }

                    sr.Close();

                    dtgAdatok.ItemsSource = null;
                    dtgAdatok.ItemsSource = orszagok;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Információ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void BtnLEGKiiratas_Click(object sender, RoutedEventArgs e)
        {
            var item = CbLegnagyobbLegkisebb.SelectedItem as ComboBoxItem;
            if (item == null)
            {
                dtgAdatok.ItemsSource = null;
                return;
            }

            string valasztas = item.Tag?.ToString() ?? "";

            if (valasztas == "min")
            {
                var min = orszagok.OrderBy(o => o.nepesseg).FirstOrDefault();
                dtgAdatok.ItemsSource = min == null ? null : new List<Orszag> { min };
            }
            else if (valasztas == "max")
            {
                var max = orszagok.OrderByDescending(o => o.nepesseg).FirstOrDefault();
                dtgAdatok.ItemsSource = max == null ? null : new List<Orszag> { max };
            }
            else
            {
                dtgAdatok.ItemsSource = null;
            }
        }

        private void RbTobbMint10M_Checked(object sender, RoutedEventArgs e)
        {
            int db = orszagok.Count(o => o.nepesseg > 10000000);
            TbMegszamolEredmeny.Text = db.ToString();
        }

        private void RbLegfeljebb10M_Checked(object sender, RoutedEventArgs e)
        {
            int db = orszagok.Count(o => o.nepesseg < 10000000);
            TbMegszamolEredmeny.Text = db.ToString();
        }

        private void BtnAtlagNepesseg_Click(object sender, RoutedEventArgs e)
        {
            double atlag = orszagok.Average(o => o.nepesseg);
            TbMegszamolEredmeny.Text = atlag.ToString();
        }

        private void BtnKilepes_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BTNEUKiir_Click(object sender, RoutedEventArgs e)
        {
            var win = new Europa(orszagok);
            win.ShowDialog();
        }

    }
}