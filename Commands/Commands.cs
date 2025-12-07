using System;
using System.Linq;
using StarWarsDuel.Services;
using StarWarsDuel.Repositories;
using StarWarsDuel.Entities;

namespace StarWarsDuel.Commands
{
    public interface ICommand
    {
        string Name { get; }
        void Execute();
    }

    public class HelpCommand : ICommand
    {
        public string Name => "help";
        public void Execute()
        {
            Console.WriteLine("Список команд:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("exit - вихід з програми");
            Console.WriteLine("display - показ усіх гравців (з ID та рейтингом)");
            Console.WriteLine("addplayer - додати нового гравця");
            Console.WriteLine("deleteplayer - видалити гравця за іменем");
            Console.WriteLine("battle - провести битву між двома гравцями за числовим ID, обравши планету"); // ЗМІНА
        }
    }

    public class ExitCommand : ICommand
    {
        public string Name => "exit";
        public void Execute()
        {
            Console.WriteLine("Вихід з програми...");
            Environment.Exit(0);
        }
    }

    public class DisplayCommand : ICommand
    {
        private readonly IPlayerService _playerService;
        public DisplayCommand(IPlayerService playerService) => _playerService = playerService;
        public string Name => "display";

        public void Execute()
        {
            var players = _playerService.GetAllPlayers();
            if (!players.Any())
                Console.WriteLine("Гравців немає.");
            else
            {
                Console.WriteLine("=== Список гравців ===");
                foreach (var p in players)
                    Console.WriteLine($"ID: {p.Id}, {p.Name} ({p.AccountType}) - Рейтинг: {p.Rating}");
            }
        }
    }

    public class AddPlayerCommand : ICommand
    {
        private readonly IPlayerService _playerService;
        private readonly IAccountTypeService _accountTypeService;

        public AddPlayerCommand(IPlayerService playerService, IAccountTypeService accountTypeService)
        {
            _playerService = playerService;
            _accountTypeService = accountTypeService;
        }

        public string Name => "addplayer";

        public void Execute()
        {
            Console.Write("Введіть ім'я нового гравця: ");
            var name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Ім'я не може бути порожнім.");
                return;
            }

            Console.Write("Введіть тип акаунту (JediOrder, GalacticEmpire, RebelAlliance): ");
            var typeName = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(typeName)) typeName = "RebelAlliance";

            var accountType = _accountTypeService.GetOrCreate(typeName);

            var newPlayer = new Player
            {
                Name = name,
                AccountType = accountType,
            };

            _playerService.AddPlayer(newPlayer);
            Console.WriteLine($"Гравець {name} доданий успішно! ID: {newPlayer.Id}");
        }
    }

    public class DeletePlayerCommand : ICommand
    {
        private readonly IPlayerService _playerService;

        public DeletePlayerCommand(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public string Name => "deleteplayer";

        public void Execute()
        {
            Console.Write("Введіть ім'я гравця для видалення: ");
            var delName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(delName))
            {
                Console.WriteLine("Ім'я не може бути порожнім.");
                return;
            }

            _playerService.DeletePlayer(delName);
        }
    }

    public class BattleCommand : ICommand
    {
        private readonly IPlayerService _playerService;
        private readonly IPlanetService _planetService;

        public BattleCommand(IPlayerService playerService, IPlanetService planetService)
        {
            _playerService = playerService;
            _planetService = planetService;
        }

        public string Name => "battle";

        public void Execute()
        {
            var planets = _planetService.GetAllPlanets();
            Console.WriteLine("\nДоступні планети (ID та Клімат) ");
            foreach (var p in planets)
            {
                Console.WriteLine($"ID: {p.Id}, Назва: {p.Name}, Клімат: {p.Climate}");
            }
            Console.WriteLine("--------------------------------------");

            Console.Write("Введіть ID першого гравця (p1): ");
            var p1IdString = Console.ReadLine()?.Trim();
            Console.Write("Введіть ID другого гравця (p2): ");
            var p2IdString = Console.ReadLine()?.Trim();

            Console.Write("Введіть ID планети: ");
            var planetIdString = Console.ReadLine()?.Trim();

            if (!long.TryParse(p1IdString, out long p1Id) ||
                !long.TryParse(p2IdString, out long p2Id) ||
                !long.TryParse(planetIdString, out long planetId))
            {
                Console.WriteLine("Помилка: Усі ID мають бути цілими числами (1, 2, 3...).");
                Console.WriteLine("Використовуйте 'display' для перегляду ID гравців.");
                return;
            }
            _playerService.DuelInteractive(p1Id, p2Id, planetId);
        }
    }
}