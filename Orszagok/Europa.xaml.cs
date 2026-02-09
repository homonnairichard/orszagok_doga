using System.Windows;

namespace Orszagok
{
    public partial class Europa : Window
    {
        private readonly List<Orszag> orszagok;

        public Europa(List<Orszag> orszagok)
        {
            InitializeComponent();

            this.orszagok = orszagok ?? new List<Orszag>();

            EuropaiOrszagok.ItemsSource = this.orszagok
                .Where(o => !string.IsNullOrWhiteSpace(o.kontinens) && o.kontinens.Contains("Európa"))
                .Select(o => $"{o.nev} {o.nepesseg}")
                .ToList();
        }
    }
}
