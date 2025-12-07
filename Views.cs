using System;

namespace StarWarsDuel.DTOs
{
    public class PlayerDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string AccountType { get; set; }
        public int Rating { get; set; }
    }

    public class AccountTypeDTO
    {
        public long Id { get; set; }
        public string TypeName { get; set; }
    }

    public class GameDTO
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
    }

    public class EquipmentDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Power { get; set; }
    }

    public class SkillDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
    }

    public class PlanetDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Climate { get; set; }
    }
}