using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer segment unit repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ICustomerSegmentUnitRepository" />
    public class CustomerSegmentUnitRepository : RepositoryBase, ICustomerSegmentUnitRepository
    {
        #region Methods

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <returns>
        /// Returns customer segments units.
        /// </returns>
        public ICollection<CustomerSegmentUnit> GetCustomerSegmentUnits()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegmentUnits.Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the customer segment unit names.
        /// </summary>
        /// <param name="segmentUnitIds">The segment unit ids.</param>
        /// <returns>
        /// Returns the customer segment unit names.
        /// </returns>
        public ICollection<string> GetCustomerSegmentUnitNames(ICollection<long> segmentUnitIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegmentUnits.Where(x => segmentUnitIds.Contains(x.Id)).Select(x => x.Name).Distinct().ToList();
            }
        }
        #endregion
    }
}
