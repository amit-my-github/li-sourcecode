namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the book contract management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookCollectionAccessManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Applies the library book collection access.
        /// </summary>
        /// <returns>
        /// Returns response
        /// </returns>
        string ApplyLibraryBookCollectionAccess();

        #endregion
    }
}