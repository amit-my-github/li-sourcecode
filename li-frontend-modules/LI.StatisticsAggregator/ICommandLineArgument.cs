namespace LI.StatisticsAggregator
{
    /// <summary>
    /// Interface for the command line manager.
    /// </summary>
    public interface ICommandLineArgument
    {
        #region Methods

        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true if all command line arguments are correct otherwise it's return false
        /// </returns>
        bool Parser(string[] args);

        #endregion
    }
}
