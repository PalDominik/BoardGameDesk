using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesk_PLD
{
    public class BoardGame
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Category { get; private set; }
        public int Players { get; private set; }

        public BoardGame(int id, string name, string category, int players)
        {
            Id = id;
            Name = name;
            Category = category;
            Players = players;
        }
    }

}
