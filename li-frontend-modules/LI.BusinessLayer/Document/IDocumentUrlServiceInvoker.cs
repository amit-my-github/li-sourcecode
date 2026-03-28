namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document URL service invoker.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentUrlServiceInvoker : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Invokes the service by specified document identifier to get document url.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the document url.
        /// </returns>
        string Invoke(string documentId);

        #endregion
    }
}
