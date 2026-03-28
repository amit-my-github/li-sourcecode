using System.Collections.Generic;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// Net promoter score chart response class
    /// </summary>
    public class NetPromoterScoreChartResponse
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="NetPromoterScoreChartResponse"/> class.
        /// </summary>
        public NetPromoterScoreChartResponse()
        {
            Years = new List<string>();
            Impressions = new List<long>();
            Responses = new List<long>();
            Promoters = new List<int>();
            Passives = new List<int>();
            Detractors = new List<int>();
            Scores = new List<int>();
            TotalScore = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets or sets the impressions.
        /// </summary>
        /// <value>
        /// The impressions.
        /// </value>
        public ICollection<long> Impressions { get; private set; }

        /// <summary>
        /// Gets or sets the responses.
        /// </summary>
        /// <value>
        /// The responses.
        /// </value>
        public ICollection<long> Responses { get; private set; }

        /// <summary>
        /// Gets or sets the promoters.
        /// </summary>
        /// <value>
        /// The promoters.
        /// </value>
        public ICollection<int> Promoters { get; private set; }

        /// <summary>
        /// Gets or sets the passives.
        /// </summary>
        /// <value>
        /// The passives.
        /// </value>
        public ICollection<int> Passives { get; private set; }

        /// <summary>
        /// Gets or sets the detractors.
        /// </summary>
        /// <value>
        /// The detractors.
        /// </value>
        public ICollection<int> Detractors { get; private set; }

        /// <summary>
        /// Gets the scores.
        /// </summary>
        /// <value>
        /// The scores.
        /// </value>
        public ICollection<int> Scores { get; private set; }

        /// <summary>
        /// Gets or sets the total score.
        /// </summary>
        /// <value>
        /// The total score.
        /// </value>
        public ICollection<int> TotalScore { get; private set; }

        /// <summary>
        /// Gets or sets the type of the report period.
        /// </summary>
        /// <value>
        /// The type of the report period.
        /// </value>
        public string ReportPeriodType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is response.
        /// </summary>
        /// <value>
        /// true if this instance is response; otherwise, false.
        /// </value>
        public bool IsResponse { get; set; }

        #endregion
    }
}
