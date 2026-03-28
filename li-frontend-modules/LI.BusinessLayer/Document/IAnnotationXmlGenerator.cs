using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the annotation XML generator.
    /// </summary>
    public interface IAnnotationXmlGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the XML for add annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        string GenerateAddAnnotationXml(SaveAnnotationRequest request);

        /// <summary>
        /// Generates the XML for update annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        UpdateXmlResponse GenerateUpdateAnnotationXml(SaveAnnotationRequest request);

        /// <summary>
        /// Generates the delete request query string.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns delete request query string
        /// </returns>
        DeleteResponse GenerateDeleteRequestQueryString(DeleteAnnotationRequest request);

        #endregion
    }
}
