using System;
using System.Collections.Generic;
using System.Linq;

namespace StarWarsDuel.Commands
{
    public class CommandManager
    {
        private readonly List<ICommand> _commands;

        public CommandManager()
        {
            _commands = new List<ICommand>();
        }

        public void Register(ICommand command) => _commands.Add(command);

        public void ExecuteCommand(string input)
        {
            var cmd = _commands.FirstOrDefault(c => c.Name.Equals(input, StringComparison.OrdinalIgnoreCase));
            if (cmd != null)
                cmd.Execute();
            else
                Console.WriteLine("Невідома команда. Введіть 'help' для списку команд.");
        }

        public void ListCommands()
        {
            Console.WriteLine("Доступні команди:");
            foreach (var c in _commands)
                Console.WriteLine(c.Name);
        }
    }
}

