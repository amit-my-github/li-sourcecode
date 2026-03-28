using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for access code list.
    /// </summary>
    public interface IAccessCodeList : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>Returns access code list</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Model.BusinessModel.Search.AccessCodes> GetAccessCodes();

        #endregion
    }
}
