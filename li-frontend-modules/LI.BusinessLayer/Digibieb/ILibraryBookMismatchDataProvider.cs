namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the Library book data mismatch provider
    /// </summary>
    public interface ILibraryBookMismatchDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Find the data.
        /// </summary>
        /// <returns>
        /// Return status
        /// </returns>
        string Find();

        #endregion
    }
}
