using System.Collections.Generic;
using System.Linq;
using GeekTrust.common;
using GeekTrust.Model;
using GeekTrust.Wrapper;

namespace GeekTrust.Deserlization
{
    public class CommandsDeserializer
    {
        private static bool IsValid(string command)
        {
            var commandName = command.Trim();
            return commandName == Constants.CurrentPortfolio || commandName == Constants.AddStock ||
                   commandName == Constants.CalculateOverlap || commandName == Constants.OverlapPercentage;
        }

        public static List<Command> Deserialize(IFileWrapper fileWrapper, string path)
        {
            var commands = new List<Command>();
            var input = fileWrapper.ReadAllText(path);
            if (string.IsNullOrEmpty(input))
            {
                return commands;
            }

            var commandsWithArgs = input.Split('\n');

            foreach (var command in commandsWithArgs)
            {
                if (string.IsNullOrEmpty(command.Trim())) continue;
                var commandWithArgs = command.Trim().Split(' ');
                var commandName = commandWithArgs[0].Trim();
                if (!IsValid(commandName)) continue;
                var arguments = commandWithArgs.Skip(1)
                    .Where(s => !string.IsNullOrWhiteSpace(s.Trim()))
                    .Select(s => s.Trim())
                    .ToList();
                commands.Add(new Command(commandName, arguments));
            }

            return commands;
        }
    }
}