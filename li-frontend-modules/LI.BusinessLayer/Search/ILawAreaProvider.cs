using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the law area provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILawAreaProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns law areas
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetLawAreas();

        #endregion
    }
}
