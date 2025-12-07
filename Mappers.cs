using StarWarsDuel.Entities;
using StarWarsDuel.DTOs;

namespace StarWarsDuel.Mappers
{
    public static class Mapper
    {
        public static PlayerDTO ToDTO(Player player)
        {
            return new PlayerDTO
            {
                Id = player.Id,
                Name = player.Name,
                AccountType = player.AccountType?.TypeName,
                Rating = player.Rating
            };
        }

        public static AccountTypeDTO ToDTO(AccountType type)
        {
            return new AccountTypeDTO
            {
                Id = type.Id,
                TypeName = type.TypeName
            };
        }

        public static GameDTO ToDTO(Game game)
        {
            return new GameDTO
            {
                Id = game.Id,
                Title = game.Title,
                Location = game.Location?.Name
            };
        }

        public static EquipmentDTO ToDTO(Equipment eq)
        {
            return new EquipmentDTO
            {
                Id = eq.Id,
                Name = eq.Name,
                Power = eq.Power
            };
        }

        public static SkillDTO ToDTO(Skill skill)
        {
            return new SkillDTO
            {
                Id = skill.Id,
                Name = skill.Name,
                Damage = skill.Damage
            };
        }

        public static PlanetDTO ToDTO(Planet planet)
        {
            return new PlanetDTO
            {
                Id = planet.Id,
                Name = planet.Name,
                Climate = planet.Climate
            };
        }
    }
}