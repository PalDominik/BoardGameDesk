using MySql.Data.MySqlClient;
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
using System.Xml.Linq;

namespace BoardGameDesk_PLD
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Frissit();
        }

        // Táblázat és kategória-lista feltöltése
        private void Frissit()
        {
            try
            {
                var lista = Statisztika.Beolvas();
                dgGames.ItemsSource = lista;
                cb_BoardgameCategory.ItemsSource = lista.Select(b => b.Category).Distinct().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült kapcsolódni az adatbázishoz!\n" + ex.Message,
                                "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void Felvetel_Click(object sender, RoutedEventArgs e)
        {
            string nev = tb_BoardgameName.Text.Trim();
            string kat = cb_BoardgameCategory.Text.Trim();
            string jatekosok = tb_BoardgamePlayers.Text.Trim();

            if (nev == "" || kat == "" || jatekosok == "")
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!", "Hiba");
                return;
            }
            if (!int.TryParse(jatekosok, out int db) || db <= 0)
            {
                MessageBox.Show("A játékosok száma pozitív egész szám legyen!", "Hiba");
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(Statisztika.ConnStr))
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "INSERT INTO boardgames (name, category, players) VALUES (@n, @c, @p)", conn);
                    cmd.Parameters.AddWithValue("@n", nev);
                    cmd.Parameters.AddWithValue("@c", kat);
                    cmd.Parameters.AddWithValue("@p", db);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sikertelen felvétel: " + ex.Message, "Hiba");
                return;
            }

            Frissit();
            tb_BoardgameName.Clear();
            cb_BoardgameCategory.Text = "";
            tb_BoardgamePlayers.Clear();
            MessageBox.Show("A társasjáték sikeresen felvéve!", "Siker");
        }


    }
}