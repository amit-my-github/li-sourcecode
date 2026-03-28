using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert filter generator interface.
    /// </summary>
    public interface IAlertFilterGenerator : IBusinessBase
    {
        /// <summary>
        /// Generates the alert filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="excludedFilters">The excluded filters.</param>
        /// <returns>
        /// Returns the alert filter generated query.
        /// </returns>
        string GenerateAlertFilter(ICollection<string> filters, ICollection<string> excludedFilters);
    }
}
