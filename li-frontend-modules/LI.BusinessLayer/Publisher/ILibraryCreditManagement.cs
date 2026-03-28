using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the library credit management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCreditManagement : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string Add(LibraryCredit libraryCredit);

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        void ChangeStatus(LibraryCredit libraryCredit);

        #endregion
    }
}
