using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for Document option provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentOptionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the document option.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <returns>Returns document options response</returns>
        DocumentOptionResponse GetOption(DocumentOptionRequest documentOptionRequest);

        #endregion
    }
}
