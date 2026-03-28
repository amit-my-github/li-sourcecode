using LI.Data.Entity.DTO;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the highlight document repository.
    /// </summary>
    public interface IHighlightDocumentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the highlighting information.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>Return highlight document information</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        HighlightDocumentDTO GetHighlightingInformation(string urlPrefix);

        #endregion
    }
}