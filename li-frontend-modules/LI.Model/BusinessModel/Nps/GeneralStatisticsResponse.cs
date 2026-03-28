namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// General NPS statistics response class
    /// </summary>
    public class GeneralStatisticsResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the final score.
        /// </summary>
        /// <value>
        /// The final score.
        /// </value>
        public int FinalScore { get; set; }

        /// <summary>
        /// Gets or sets the current month NPS.
        /// </summary>
        /// <value>
        /// The current month NPS.
        /// </value>
        public int CurrentMonthScore { get; set; }

        /// <summary>
        /// Gets or sets the current year NPS.
        /// </summary>
        /// <value>
        /// The current year NPS.
        /// </value>
        public int CurrentYearScore { get; set; }

        /// <summary>
        /// Gets or sets the current month impressions.
        /// </summary>
        /// <value>
        /// The current month impressions.
        /// </value>
        public long CurrentMonthImpressions { get; set; }

        /// <summary>
        /// Gets or sets the current year impressions.
        /// </summary>
        /// <value>
        /// The current year impressions.
        /// </value>
        public long CurrentYearImpressions { get; set; }

        /// <summary>
        /// Gets or sets the current month responses.
        /// </summary>
        /// <value>
        /// The current month responses.
        /// </value>
        public long CurrentMonthResponses { get; set; }

        /// <summary>
        /// Gets or sets the current year responses.
        /// </summary>
        /// <value>
        /// The current year responses.
        /// </value>
        public long CurrentYearResponses { get; set; }

        /// <summary>
        /// Gets or sets the over all responses.
        /// </summary>
        /// <value>
        /// The over all responses.
        /// </value>
        public double FinalResponses { get; set; }

        /// <summary>
        /// Gets or sets the month responses.
        /// </summary>
        /// <value>
        /// The month responses.
        /// </value>
        public double MonthResponses { get; set; }

        /// <summary>
        /// Gets or sets the year responses.
        /// </summary>
        /// <value>
        /// The year responses.
        /// </value>
        public double YearResponses { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is response.
        /// </summary>
        /// <value>
        /// true if this instance is response; otherwise, false.
        /// </value>
        public bool IsResponse { get; set; }

        /// <summary>
        /// Gets or sets the current month score for companies.
        /// </summary>
        /// <value>
        /// The current month score for companies.
        /// </value>
        public int CurrentMonthScoreForCompanies { get; set; }

        /// <summary>
        /// Gets or sets the current year score for companies.
        /// </summary>
        /// <value>
        /// The current year score for companies.
        /// </value>
        public int CurrentYearScoreForCompanies { get; set; }

        /// <summary>
        /// Gets or sets the company final score.
        /// </summary>
        /// <value>
        /// The company final score.
        /// </value>
        public int CompanyFinalScore { get; set; }

        /// <summary>
        /// Gets or sets the company final responses.
        /// </summary>
        /// <value>
        /// The company final responses.
        /// </value>
        public double CompanyFinalResponses { get; set; }

        #endregion
    }
}
