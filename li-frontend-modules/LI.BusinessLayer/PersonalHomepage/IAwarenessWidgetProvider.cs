using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for awareness widget provider.
    /// </summary>
    public interface IAwarenessWidgetProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the information of newly added documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the newly added documents information.
        /// </returns>
        AwarenessNewDocumentsResponse GetInformationOfNewlyAddedDocuments(AwarenessNewDocumentsRequest request);

        #endregion
    }
}
