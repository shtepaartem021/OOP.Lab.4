using System.Collections.Generic;
using StarWarsDuel.Entities;

namespace StarWarsDuel.Database
{
    public class StarWarsDb
    {
        public List<Player> Players { get; set; } = new();
        public List<AccountType> AccountTypes { get; set; } = new();
        public List<Game> Games { get; set; } = new();
        public List<Planet> Planets { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
        public List<Equipment> Equipments { get; set; } = new();
    }
}
