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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //[
        //{"id":1,
        //"name":"Phil Taylor",
        //"birth_date":"1960-08-10",
        //"world_ch_won":16,
        //"profile_url":"https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)",
        //"image_url":"https://www.sulla.hu/Phil_Taylor.jpg"},


        public class Player
        {
            public int id { get; set; }
            public string name { get; set; }
            public string birth_date { get; set; }
            public int world_ch_won { get; set; }
            public string profile_url { get; set; }
            public string image_url { get; set; }


            public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
            {
                this.id = id;
                this.name = name;
                this.birth_date = birth_date;
                this.world_ch_won = world_ch_won;
                this.profile_url = profile_url;
                this.image_url = image_url;
            }
        }


        private readonly string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async Task LoadPlayers()
        {
            try
            {
                List<Player> jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                DataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            Player p = DataGrid.SelectedItem as Player;
            if (p != null)
            {
                kep.Source = new BitmapImage(new Uri(p.image_url));
            }
        }


        private async void hozzaadas_click(object sender, RoutedEventArgs e)
        {
            Player player = new Player(-1, "Halász Gergely", "2008-05-27", 0,
                "",
                "https://scontent-vie1-1.xx.fbcdn.net/v/t39.30808-6/899596459_2228973394381223_6160612376231066100_n.jpg?stp=dst-jpg_tt6&cstp=mx2043x2048&ctp=s2043x2048&_nc_cat=103&_nc_map=urlgen_bucketless&ccb=1-7&_nc_sid=6ee11a&_nc_ohc=A7VEp-c0fI0Q7kNvwEt_AOI&_nc_oc=Adq1vbuTfhk2PhyQiLMtAXD-388Mjmpj3l8aAtIElFdpTzAncnSI_U-7Sy-Pjy2CwLQUS5cgb4y01yKPa4xEzz-N&_nc_zt=23&_nc_ht=scontent-vie1-1.xx&_nc_gid=nqr9bJew2UtDmVhsvliivQ&_nc_ss=7a3a8&oh=00_AQXWUG8SChpNelbO7hOW49hBZ81xXyveegzVKVNtSRVX4A&oe=6B1DC61B");
            var t = await client.PostAsJsonAsync(url, player);
            LoadPlayers();


        }
    }
}