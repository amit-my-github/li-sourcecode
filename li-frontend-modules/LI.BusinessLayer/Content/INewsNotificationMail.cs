using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the news notification mail class.
    /// </summary>
    public interface INewsNotificationMail : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the notification email.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Boolean to indicate status of operation
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        bool SendNotificationEmail(News news);

        #endregion
    }
}