using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace darts
{
    public class Player
    {
        //        id	1
        //name	"Phil Taylor"
        //birth_date	"1960-08-10"
        //world_ch_won	16
        //profile_url	"https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)"
        //image_url	"https://www.sulla.hu/Phil_Taylor.jpg"
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }
    }
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly string url = "http://darts.sulla.hu/darts/";
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async Task LoadPlayers()
        {
            List<Player> jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
            datagrid.ItemsSource = jatekosok;

        }
        public void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (datagrid.SelectedItem is Player)
            {
                Player p = datagrid.SelectedItem as Player;
                kep.Source = new BitmapImage(new Uri(p.image_url));
                nev.Content = p.name;
            }
        }

        private async void UjJatekos_Click(object sender, RoutedEventArgs e)
        {
            Player player = new Player
            {
                id = 0,
                name = "Barta Ádám",
                birth_date = "",
                world_ch_won = 0,
                profile_url = "",
                image_url = ""
            };

            var response = await client.PostAsJsonAsync(url, player);
            if (response.IsSuccessStatusCode)
            {
                await LoadPlayers();
            }
            else
            {
                MessageBox.Show($"Hiba: {response.StatusCode}");
            }
        }

        private async void Torles_Click(object sender, RoutedEventArgs e)
        {
            if (datagrid.SelectedItem is Player p)
            {
                var response = await client.DeleteAsync($"{url}{p.id}");
                if (response.IsSuccessStatusCode)
                {
                    kep.Source = null;
                    nev.Content = "";
                    await LoadPlayers();
                }
                else
                {
                    MessageBox.Show($"Hiba a törléskor: {response.StatusCode}");
                }
            }
            else
            {
                MessageBox.Show("Előbb válassz ki egy játékost a táblázatból!");
            }
        }

        private async void Modositas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (datagrid.SelectedItem is Player p)
                {
                    var ujEredmeny = int.Parse(ujeredmeny.Text);
                    p.world_ch_won = ujEredmeny;
                    var response = await client.PutAsJsonAsync($"{url}{p.id}", p);
                    if (response.IsSuccessStatusCode)
                    {
                        await LoadPlayers();
                    }
                    else
                    {
                        MessageBox.Show($"Hiba a módosításkor: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a módosításkor: {ex.Message}");
            }
        }
    }
}