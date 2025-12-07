using System;
using System.Text;
using StarWarsDuel.Database;
using StarWarsDuel.Entities;
using StarWarsDuel.Repositories;
using StarWarsDuel.Services;
using StarWarsDuel.Commands;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var db = new StarWarsDb();

        var playerRepo = new PlayerRepository(db.Players);
        var skillRepo = new SkillRepository(db.Skills);
        var planetRepo = new PlanetRepository(db.Planets);
        var accountTypeRepo = new AccountTypeRepository(db.AccountTypes);

        var accountTypeService = new AccountTypeService(accountTypeRepo);

        var playerService = new PlayerService(playerRepo, planetRepo);
        var skillService = new SkillService(skillRepo);
        var planetService = new PlanetService(planetRepo);

        planetService.AddPlanet(new Planet { Name = "Tatooine", Climate = "Desert" });
        planetService.AddPlanet(new Planet { Name = "Dagobah", Climate = "Swamp" });

        var jediType = accountTypeService.GetOrCreate("JediOrder");
        var empireType = accountTypeService.GetOrCreate("GalacticEmpire");
        var rebelType = accountTypeService.GetOrCreate("RebelAlliance");

        var forcePush = new Skill { Name = "Force Push", Damage = 50 };
        var forceChoke = new Skill { Name = "Force Choke", Damage = 60 };
        skillService.AddSkill(forcePush);
        skillService.AddSkill(forceChoke);

        playerService.AddPlayer(new Player
        {
            Name = "Luke Skywalker",
            AccountType = jediType,
            Skills = { forcePush },
            Equipments = { new Equipment { Name = "Lightsaber", Power = 100 } }
        });

        playerService.AddPlayer(new Player
        {
            Name = "Darth Vader",
            AccountType = empireType,
            Skills = { forceChoke },
            Equipments = { new Equipment { Name = "Red Lightsaber", Power = 120 } }
        });

        playerService.AddPlayer(new Player
        {
            Name = "Han Solo",
            AccountType = rebelType,
            Skills = { },
            Equipments = { new Equipment { Name = "Blaster", Power = 80 } }
        });

        var manager = new CommandManager();
        manager.Register(new HelpCommand());
        manager.Register(new ExitCommand());
        manager.Register(new DisplayCommand(playerService));

        manager.Register(new AddPlayerCommand(playerService, accountTypeService));
        manager.Register(new DeletePlayerCommand(playerService));

        manager.Register(new BattleCommand(playerService, planetService));

        Console.WriteLine("Ласкаво просимо у систему управління StarWars Duel");
        Console.WriteLine("Введіть 'help' для списку команд.");

        while (true)
        {
            Console.Write("\n> ");
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(input))
                manager.ExecuteCommand(input);
        }
    }
}