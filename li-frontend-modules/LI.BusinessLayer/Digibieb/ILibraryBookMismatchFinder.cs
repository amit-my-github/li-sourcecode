using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the Library book mismatch finder
    /// </summary>
    public interface ILibraryBookMismatchFinder : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Finds mismatch library books.
        /// </summary>
        /// <returns>
        ///  Return mismatch books collection
        /// </returns>
        ICollection<LibraryBookDataMismatch> Find();

        #endregion
    }
}
