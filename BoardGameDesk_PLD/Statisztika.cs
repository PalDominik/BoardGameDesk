using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesk_PLD
{
    public class Statisztika
    {
        public const string ConnStr = "server=localhost;database=boardgamedb;uid=root;pwd=;charset=utf8mb4";

        private List<BoardGame> boardgames = new List<BoardGame>();
        public static List<BoardGame> Beolvas()
        {
            var lista = new List<BoardGame>();
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT id, name, category, players FROM boardgames", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int Id = r.GetInt32("id");
                        string Name = r.GetString("name");
                        string Category = r.GetString("category");
                        int Players = r.GetInt32("players");
                        BoardGame help_board = new BoardGame(Id, Name, Category, Players);
                        lista.Add(help_board);
                    }
                }
            }
            return lista;
        }


        public static void Futtat()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var stat = new Statisztika();
            try
            {
                stat.boardgames = Beolvas();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba az adatbázishoz kapcsolódáskor: " + ex.Message);
                Console.ReadLine();
                Environment.Exit(1);
            }

            stat.Szam();
            stat.Legtobb();
            stat.LegalabbNegy();
            stat.Kategoria();

            Console.WriteLine();
            Console.WriteLine("Kilépéshez nyomj Entert...");
            Console.ReadLine();
        }

        private void Szam()
        {
            Console.WriteLine("Társasjátékok száma: " + boardgames.Count);
        }

        private void Legtobb()
        {
            BoardGame max = boardgames[0];
            foreach (var b in boardgames)
            {
                if (b.Players > max.Players) max = b;
            }
            Console.WriteLine("A legtöbb játékossal játszható társasjáték: " + max.Name);
            Console.WriteLine("Kategória: " + max.Category);
            Console.WriteLine("Játékosok száma: " + max.Players);
        }

        private void LegalabbNegy()
        {
            int db = 0;
            foreach (var b in boardgames)
            {
                if (b.Players >= 4) db++;
            }
            Console.WriteLine("Legalább 4 játékossal játszható társasjátékok száma: " + db);
        }

        private void Kategoria()
        {
            Console.Write("Add meg a keresett kategóriát: ");
            string kat = Console.ReadLine().Trim();
            bool van = false;
            foreach (var b in boardgames)
            {
                if (b.Category.ToLower() == kat.ToLower())
                {
                    Console.WriteLine(b.Name + " - " + b.Players + " játékos");
                    van = true;
                }
            }
            if (!van) Console.WriteLine("Nincs ilyen kategóriájú társasjáték");
        }
    }
}
