namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for metadata uploader class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IMetadataUploader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Uploads academic bookshop metadata xml
        /// </summary>
        /// <returns>Returns response status</returns>
        string Upload();

        #endregion
    }
}