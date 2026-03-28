using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.UserSatisfactionScore
{
    /// <summary>
    /// User satisfaction score data class
    /// </summary>
    public class UserSatisfactionScoreData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSatisfactionScoreData"/> class.
        /// </summary>
        public UserSatisfactionScoreData()
        {
            CustomerSegmentItems = new List<CustomerSegment>();
            Companies = new List<CompanyData>();
            CustomerSegmentUnitItems = new List<CustomerSegmentUnit>();
            Charts = new List<ChartData>();
            Years = new List<string>();
            PreviousYearChartData = new List<ChartData>();
            NpsScoreData = new List<ChartData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegmentItems { get; private set; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; private set; }

        /// <summary>
        /// Gets the customer segment unit items.
        /// </summary>
        /// <value>
        /// The customer segment unit items.
        /// </value>
        public ICollection<CustomerSegmentUnit> CustomerSegmentUnitItems { get; private set; }

        /// <summary>
        /// Gets or sets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public ICollection<ChartData> Charts { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets the NPS score data.
        /// </summary>
        /// <value>
        /// The NPS score data.
        /// </value>
        public ICollection<ChartData> NpsScoreData { get; private set; }

        #endregion
    }
}
