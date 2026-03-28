namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Interface for the processor.
    /// </summary>
    public interface IProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        void Process(string filePath);

        #endregion
    }
}