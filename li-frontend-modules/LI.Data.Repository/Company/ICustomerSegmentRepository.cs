using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// ICustomerSegmentRepository interface
    /// </summary>
    public interface ICustomerSegmentRepository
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
        /// Gets the customer segment.
        /// </summary>
        /// <returns>
        /// Returns customer segment dto
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CustomerSegmentDTO> GetCustomerSegment();

        /// <summary>
        /// Gets the customer segment detail.
        /// </summary>
        /// <returns>Returns customer segment detail.</returns>
        CustomerSegmentDTO GetCustomerSegment(long segmentId);

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.CustomerSegment> GetCustomerSegments();

        /// <summary>
        /// Gets the customer segment of company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Customer segment dto
        /// </returns>
        CustomerSegmentDTO GetCustomerSegmentOfCompany(int companyId);

        /// <summary>
        /// Gets the customer segment names.
        /// </summary>
        /// <param name="segmentIds">The segment ids.</param>
        /// <returns>
        /// Returns customer segment names
        /// </returns>
        ICollection<string> GetCustomerSegmentNames(ICollection<long> segmentIds);

        #endregion
    }
}
