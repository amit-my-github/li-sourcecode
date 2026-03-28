namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// command line parser class
    /// </summary>
    public interface ICommandLineParser
    {
        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true if success; otherwise false
        /// </returns>
        bool Parse(string[] args);
    }
}
