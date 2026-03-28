namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the log processor factory.
    /// </summary>
    public interface ILogProcessorFactory : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the processor.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <returns>
        /// Returns log processor
        /// </returns>
        ILogProcessor GetProcessor(string messageType);

        #endregion
    }
}
