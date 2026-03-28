namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// Interface for the file generator.
    /// </summary>
    public interface IXmlGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the document.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>
        /// Returns byte array of genrated document
        /// </returns>
        byte[] GenerateDocument(DossierData dossier);

        #endregion
    }
}