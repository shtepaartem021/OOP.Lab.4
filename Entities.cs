using System;
using System.Collections.Generic;

namespace StarWarsDuel.Entities
{
    public interface IEntity
    {
        long Id { get; set; }
    }

    public class Player : IEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }
        public AccountType AccountType { get; set; }
        public List<Skill> Skills { get; set; } = new();
        public List<Equipment> Equipments { get; set; } = new();
        public int Rating { get; set; } = 0;

        public override string ToString() =>
            $"{Name} (Id: {Id}) — Rating {Rating}";
    }

    public class AccountType : IEntity
    {
        public long Id { get; set; }
        public string TypeName { get; set; }
    }

    public class Game : IEntity
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public Planet Location { get; set; }
    }

    public class Equipment : IEntity
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Power { get; set; }
    }

    public class Skill : IEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }
        public int Damage { get; set; }

        public override string ToString() =>
            $"{Name} (Id: {Id}, Damage: {Damage})";
    }

    public class Planet : IEntity
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Climate { get; set; }
    }
}