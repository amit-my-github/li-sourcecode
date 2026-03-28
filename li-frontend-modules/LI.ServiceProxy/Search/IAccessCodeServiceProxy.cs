using System.Collections.Generic;
using LI.Model.BusinessModel.Search;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for access code list.
    /// </summary>
    public interface IAccessCodeServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>Return access code list.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AccessCodes> GetAccessCodes();

        #endregion
    }
}
