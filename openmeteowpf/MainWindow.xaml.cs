using openmeteowpf.Model;
using openmeteowpf.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace openmeteowpf
{
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&daily=precipitation_hours,moon_phase&hourly=temperature_2m,precipitation&timezone=auto";
        string vizurl = "https://flood-api.open-meteo.com/v1/flood?latitude=48.1033&longitude=20.7781&daily=river_discharge";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
            LoadVizhozam();
        }

        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnaposurl);

            if (hetnapos != null)
            {
                List<string> napok = new List<string>();
                List<string> orak = new List<string>();

                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    orak.Add(d.Split("T")[1]);
                }

                nap.ItemsSource = napok.Distinct().ToList();
                ora.ItemsSource = orak.Distinct().ToList();

                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private void GetHo()
        {
            if (hetnapos != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                int index = ora.SelectedIndex + (nap.SelectedIndex * 24);
                fok.Content = hetnapos.hourly.temperature_2m[index] + " °C";
                csap.Content = hetnapos.hourly.precipitation[index] + " mm";
                string[] holdak = { "🌑", "🌒", "🌓", "🌔", "🌕", "🌖", "🌗", "🌘" };
                double holdfazis = hetnapos.daily.moon_phase[nap.SelectedIndex];
                hold.Content = holdak[(int)(holdfazis * 8) % 8];
            }
        }
    

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }
        private async Task LoadVizhozam()
        {

            Vizhozam viz = await ArvizService.GetVizhozam(vizurl);
            var sorok = new List<string>();
            int db = Math.Min(14, viz.daily.time.Count);
            for (int i = 0; i < db; i++)
            {
                double? ertek = viz.daily.river_discharge[i];
                string szoveg;
                if (ertek is null)
                {
                    szoveg = "nincs adat";
                }
                else
                {
                    szoveg = ertek.Value.ToString() + " m³/s";
                }
                sorok.Add(viz.daily.time[i] + ": " + szoveg);
            }
            vizlista.ItemsSource = sorok;
        }
    }
}