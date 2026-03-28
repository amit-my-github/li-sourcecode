namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the processor.
    /// </summary>
    public interface IProcessor
    {
        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="args">The arguments.</param>
        void Process(string[] args);

        #endregion
    }
}