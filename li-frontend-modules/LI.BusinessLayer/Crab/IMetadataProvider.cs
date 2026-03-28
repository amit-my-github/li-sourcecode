namespace LI.BusinessLayer.Crab
{
    /// <summary>
    /// Interface for the meta data provider.
    /// </summary>
    public interface IMetadataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the meta data.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document meta data
        /// </returns>
        string GetData(string documentId);

        #endregion
    }
}
