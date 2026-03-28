using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Excluded publisher codes repository interface
    /// </summary>
    public interface IExcludedPublisherCodesRepository
    {
        #region Methods

        /// <summary>
        /// Gets the excluded publisher codes.
        /// </summary>
        /// <returns>Return excluded publisher codes</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetExcludedPublisherCodes();

        #endregion
    }
}