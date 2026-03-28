using LI.Model.BusinessModel.Digibieb;
using LI.Web.Areas.Administrator.Models.Library;

namespace LI.Web.Core.Library
{
    /// <summary>
    /// Interface for the library book content XML generator.
    /// </summary>
    public interface ILibraryBookContentXmlGenerator
    {
        #region Methods

        /// <summary>
        /// Generates onix file based on the library book upload request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisherFolderPath">The publisher folder path.</param>
        /// <param name="publisherFileName">Name of the publisher file.</param>
        /// <returns>Generate onix file and return file information.</returns>
        LibraryBookFile Generate(LibraryBookUploadRequest request, string publisherFolderPath, string publisherFileName);

        #endregion
    }
}