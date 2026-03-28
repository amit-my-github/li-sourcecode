using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the customer segment unit repository.
    /// </summary>
    public interface ICustomerSegmentUnitRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <returns>
        /// Returns customer segments units.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.CustomerSegmentUnit> GetCustomerSegmentUnits();

        /// <summary>
        /// Gets the customer segment unit names.
        /// </summary>
        /// <param name="segmentUnitIds">The segment unit ids.</param>
        /// <returns>
        /// Returns the customer segment unit names.
        /// </returns>
        ICollection<string> GetCustomerSegmentUnitNames(ICollection<long> segmentUnitIds);

        #endregion
    }
}
