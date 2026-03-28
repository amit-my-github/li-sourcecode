namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Log cleanup interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILogCleaner : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        /// <returns>Return status of cleanup log process.</returns>
        string Cleanup();

        #endregion

    }
}