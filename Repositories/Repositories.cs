using System;
using System.Collections.Generic;
using System.Linq;
using StarWarsDuel.Entities;

namespace StarWarsDuel.Repositories
{
    public interface IRepository<T> where T : IEntity
    {
        void Add(T entity);
        T GetById(long id);
        List<T> GetAll();
        void Update(T entity);
        void Delete(long id);
    }

    public interface IPlayerRepository : IRepository<Player> { }
    public interface IPlanetRepository : IRepository<Planet> { }
    public interface ISkillRepository : IRepository<Skill> { }
    public interface IAccountTypeRepository : IRepository<AccountType>
    {
        AccountType GetByName(string name);
    }

    public class GenericRepository<T> : IRepository<T> where T : IEntity
    {
        private readonly List<T> _collection;
        private long _nextId = 1;

        public GenericRepository(List<T> collection)
        {
            _collection = collection;
            if (_collection.Any())
                _nextId = _collection.Max(e => e.Id) + 1;
        }

        public void Add(T entity)
        {
            if (entity.Id == 0)
            {
                entity.Id = _nextId++;
            }
            _collection.Add(entity);
        }

        public T GetById(long id) => _collection.FirstOrDefault(e => e.Id == id);
        public List<T> GetAll() => _collection.ToList();

        public void Update(T entity)
        {
            var existing = GetById(entity.Id);
            if (existing == null) return;
            int index = _collection.IndexOf(existing);
            _collection[index] = entity;
        }

        public void Delete(long id)
        {
            var entity = GetById(id);
            if (entity != null) _collection.Remove(entity);
        }
    }

    public class PlayerRepository : GenericRepository<Player>, IPlayerRepository
    {
        public PlayerRepository(List<Player> collection) : base(collection) { }
    }

    public class PlanetRepository : GenericRepository<Planet>, IPlanetRepository
    {
        public PlanetRepository(List<Planet> collection) : base(collection) { }
    }

    public class SkillRepository : GenericRepository<Skill>, ISkillRepository
    {
        public SkillRepository(List<Skill> collection) : base(collection) { }
    }

    public class AccountTypeRepository : GenericRepository<AccountType>, IAccountTypeRepository
    {
        public AccountTypeRepository(List<AccountType> collection) : base(collection) { }

        public AccountType GetByName(string name)
        {
            return GetAll().FirstOrDefault(t => t.TypeName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}