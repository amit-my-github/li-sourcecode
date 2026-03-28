namespace LI.AwarenessBoxCleaner
{
    /// <summary>
    /// Interface for the awareness box cleaner processor.
    /// </summary>
    public interface IAwarenessBoxCleanerProcessor
    {
        #region Methods

        /// <summary>
        /// Imports into history awareness box and cleanup the master awareness box.
        /// </summary>
        void Cleanup();

        #endregion
    }
}
