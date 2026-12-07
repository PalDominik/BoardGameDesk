using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace BoardGameDesk_PLD
{
    internal class Adatbazis
    {
        private string connectionString = "Server=localhost;Database=boardgamedb;userid=root,pwd=";
        public Adatbazis()
        {
            List<BoardGame> help_list = new List<BoardGame>();
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
            {
                connection.Open();
                var command = new MySql.Data.MySqlClient.MySqlCommand("SELECT * FROM boardgames", connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string name = reader.GetString("name");
                    string category = reader.GetString("category");
                    int players = reader.GetInt32("players");
                    BoardGame boardGame = new BoardGame(id, name, category, players);
                    help_list.Add(boardGame);
                }
            }
            return;
        }

    }
}
