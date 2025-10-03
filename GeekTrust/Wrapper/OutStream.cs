using System;
using System.Diagnostics.CodeAnalysis;

namespace GeekTrust.Wrapper
{
    [ExcludeFromCodeCoverage]
    public class OutStream: IOutStream
    {
        public void WriteToConsole(string text)
        {
            Console.WriteLine(text);
        }
    }
}