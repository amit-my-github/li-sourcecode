using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.ProductOverview
{
    /// <summary>
    /// Product overview report response
    /// </summary>
    public class ProductOverviewReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportResponse"/> class.
        /// </summary>
        public ProductOverviewReportResponse()
        {
            ProductOverviewReportData = new List<ProductOverviewReportData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the product overview report data.
        /// </summary>
        /// <value>
        /// The product overview report data.
        /// </value>
        public ICollection<ProductOverviewReportData> ProductOverviewReportData { get; private set; }

        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        #endregion
    }
}
