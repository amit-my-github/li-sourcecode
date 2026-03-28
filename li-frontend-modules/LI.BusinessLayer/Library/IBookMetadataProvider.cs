using LI.Model.BusinessModel.Library;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the i book metadata provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookMetadataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        BookMetadata GetBookMetadata(string isbn);

        /// <summary>
        /// Gets the document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns image documents id.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        string GetImageDocumentId(string isbn);

        #endregion
    }
}
