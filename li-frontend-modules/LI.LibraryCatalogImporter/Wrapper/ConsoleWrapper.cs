using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.LibraryCatalogImporter.Wrapper
{
    /// <summary>
    /// Console Wrapper Class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ConsoleWrapper : IConsoleWrapper
    {
        /// <summary>
        /// Reads input.
        /// </summary>
        /// <returns>
        /// 
        /// </returns>
        public string ReadLine()
        {
            return Console.ReadLine();
        }
    }
}