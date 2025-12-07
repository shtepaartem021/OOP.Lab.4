using System;
using System.Collections.Generic;
using System.Linq;
using StarWarsDuel.DTOs;
using StarWarsDuel.Entities;
using StarWarsDuel.Mappers;
using StarWarsDuel.Repositories;

namespace StarWarsDuel.Services
{
    public interface IPlayerService
    {
        void AddPlayer(Player player);
        List<PlayerDTO> GetAllPlayers();
        void DuelInteractive(long player1Id, long player2Id, long planetId);
        Player GetPlayerByName(string name);
        void DeletePlayer(string name);
    }

    public interface IPlanetService
    {
        void AddPlanet(Planet planet);
        List<PlanetDTO> GetAllPlanets();
    }

    public interface ISkillService
    {
        void AddSkill(Skill skill);
        List<SkillDTO> GetAllSkills();
    }

    public interface IAccountTypeService
    {
        AccountType GetOrCreate(string typeName);
    }

    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly IPlanetRepository _planetRepo;
        private readonly Random _rnd = new Random();

        public PlayerService(IPlayerRepository playerRepo, IPlanetRepository planetRepo)
        {
            _playerRepo = playerRepo;
            _planetRepo = planetRepo;
        }

        public void AddPlayer(Player player)
        {
            _playerRepo.Add(player);
        }

        public Player GetPlayerByName(string name)
        {
            return _playerRepo.GetAll().FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void DeletePlayer(string name)
        {
            var player = GetPlayerByName(name);
            if (player != null)
            {
                _playerRepo.Delete(player.Id);
                Console.WriteLine($"Гравець {name} видалений.");
            }
            else
            {
                Console.WriteLine("Гравця не знайдено.");
            }
        }

        public List<PlayerDTO> GetAllPlayers() => _playerRepo.GetAll().Select(Mapper.ToDTO).ToList();

        public void DuelInteractive(long player1Id, long player2Id, long planetId)
        {
            var p1 = _playerRepo.GetById(player1Id);
            var p2 = _playerRepo.GetById(player2Id);
            var planet = _planetRepo.GetById(planetId);

            if (p1 == null || p2 == null)
            {
                Console.WriteLine("Гравці не знайдені.");
                return;
            }
            if (planet == null)
            {
                Console.WriteLine("Помилка: Планета з таким ID не знайдена.");
                return;
            }

            Console.WriteLine($"=== Початок дуелі: {p1.Name} vs {p2.Name} на планеті {planet.Name} ({planet.Climate}) ===");

            int p1Health = 100;
            int p2Health = 100;
            const int rounds = 3;

            int CalculateAttack(Player p)
            {
                int skillDamage = p.Skills.Sum(s => s.Damage / 3);
                int equipmentPower = p.Equipments.Sum(e => e.Power / 5);
                int randomBonus = _rnd.Next(0, 10);

                int attack = skillDamage + equipmentPower + randomBonus;

                if (planet.Climate.Equals("Desert", StringComparison.OrdinalIgnoreCase) &&
                    p.AccountType.TypeName.Equals("RebelAlliance", StringComparison.OrdinalIgnoreCase))
                {
                    attack += 10;
                    Console.WriteLine($"{p.Name} отримує +10 бонусу від клімату планети {planet.Name}.");
                }
                else if (planet.Climate.Equals("Swamp", StringComparison.OrdinalIgnoreCase) &&
                         p.AccountType.TypeName.Equals("GalacticEmpire", StringComparison.OrdinalIgnoreCase))
                {
                    attack = Math.Max(0, attack - 10);
                    Console.WriteLine($"{p.Name} отримує -10 штрафу через клімат планети {planet.Name}.");
                }
                return attack;
            }

            for (int i = 1; i <= rounds; i++)
            {
                Console.WriteLine($"\n--- Раунд {i} ---");

                if (p1Health == 0 || p2Health == 0)
                {
                    Console.WriteLine($"Раунд {i} пропущено, переможець визначений.");
                    break;
                }

                int p1Attack = CalculateAttack(p1);
                int p2Attack = CalculateAttack(p2);

                int finalP1Health = Math.Max(p1Health - p2Attack, 0);
                int finalP2Health = Math.Max(p2Health - p1Attack, 0);

                p1Health = finalP1Health;
                p2Health = finalP2Health;

                Console.WriteLine($"{p1.Name} завдає {p1Attack} урону, залишок життя {p2Health}");
                Console.WriteLine($"{p2.Name} завдає {p2Attack} урону, залишок життя {p1Health}");

                if (p1Health == 0 || p2Health == 0)
                {
                    if (i < rounds)
                    {
                        Console.WriteLine("\nБій закінчено достроково.");
                        break;
                    }
                }
            }

            Player winner;
            if (p1Health > p2Health)
            {
                winner = p1;
            }
            else if (p2Health > p1Health)
            {
                winner = p2;
            }
            else
            {
                Console.WriteLine("\nДуель завершилась нічією (однакове фінальне здоров'я)");
                return;
            }

            winner.Rating += 10;
            _playerRepo.Update(winner);
            Console.WriteLine($"\nПереможець: {winner.Name}, новий рейтинг: {winner.Rating} (Health: {p1Health}/{p2Health})");
        }
    }

    public class AccountTypeService : IAccountTypeService
    {
        private readonly IAccountTypeRepository _repo;

        public AccountTypeService(IAccountTypeRepository repo) => _repo = repo;

        public AccountType GetOrCreate(string typeName)
        {
            var existingType = _repo.GetByName(typeName);

            if (existingType != null)
            {
                return existingType;
            }

            var newType = new AccountType { TypeName = typeName };
            _repo.Add(newType);
            return newType;
        }
    }


    public class PlanetService : IPlanetService
    {
        private readonly IPlanetRepository _repo;
        public PlanetService(IPlanetRepository repo) => _repo = repo;

        public void AddPlanet(Planet planet) => _repo.Add(planet);
        public List<PlanetDTO> GetAllPlanets() => _repo.GetAll().Select(Mapper.ToDTO).ToList();
    }

    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _repo;
        public SkillService(ISkillRepository repo) => _repo = repo;

        public void AddSkill(Skill skill) => _repo.Add(skill);
        public List<SkillDTO> GetAllSkills() => _repo.GetAll().Select(Mapper.ToDTO).ToList();
    }
}