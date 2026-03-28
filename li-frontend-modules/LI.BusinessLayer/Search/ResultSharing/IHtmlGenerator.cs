
namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Interface for html generator class
    /// </summary>
    public interface IHtmlGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified documents.
        /// </summary>
        /// <param name="shareData">The share data.</param>
        /// <returns>
        /// Returns html string with documents
        /// </returns>
        string Generate(DocumentShareData shareData);

        #endregion
    }
}