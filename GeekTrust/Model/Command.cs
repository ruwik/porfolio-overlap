using System;
using System.Collections.Generic;

namespace GeekTrust.Model
{
    public class Command
    {
        public string Name;
        public List<string> Arguments;

        public Command(string name, List<string> arguments)
        {
            Name = name;
            Arguments = arguments;
        }
    }
}