using LI.BusinessLayer.Messaging.Models;

namespace LI.BusinessLayer.Messaging.EventHandlers
{
    /// <summary>
    /// Interface for the event handler.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
    public interface IEventHandler : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Handles the specified event.
        /// </summary>
        /// <param name="request">The request.</param>
        void Handle(ExportReportRequest request);

        #endregion
    }
}
