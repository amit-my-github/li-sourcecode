namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the log processor.
    /// </summary>
    public interface ILogProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Processes the specified message body.
        /// </summary>
        /// <param name="messageBody">The message body.</param>
        void Process(object messageBody);

        #endregion
    }
}
