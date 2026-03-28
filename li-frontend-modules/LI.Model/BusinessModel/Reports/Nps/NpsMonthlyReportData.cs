namespace LI.Model.BusinessModel.Reports.Nps
{
    /// <summary>
    /// NPS monthly report data class
    /// </summary>
    public class NpsMonthlyReportData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the month.
        /// </summary>
        /// <value>
        /// The month.
        /// </value>
        public string Month { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public string Score { get; set; }

        /// <summary>
        /// Gets or sets the impression.
        /// </summary>
        /// <value>
        /// The impression.
        /// </value>
        public string Impressions { get; set; }

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public string Responses { get; set; }

        /// <summary>
        /// Gets or sets the promoters.
        /// </summary>
        /// <value>
        /// The promoters.
        /// </value>
        public string Promoters { get; set; }

        /// <summary>
        /// Gets or sets the passives.
        /// </summary>
        /// <value>
        /// The passives.
        /// </value>
        public string Passives { get; set; }

        /// <summary>
        /// Gets or sets the detractors.
        /// </summary>
        /// <value>
        /// The detractors.
        /// </value>
        public string Detractors { get; set; }

        /// <summary>
        /// Gets or sets the first users.
        /// </summary>
        /// <value>
        /// The first users.
        /// </value>
        public string FirstUsers { get; set; }

        /// <summary>
        /// Gets or sets the intermediate users.
        /// </summary>
        /// <value>
        /// The intermediate users.
        /// </value>
        public string IntermediateUsers { get; set; }

        /// <summary>
        /// Gets or sets the mature users.
        /// </summary>
        /// <value>
        /// The mature users.
        /// </value>
        public string MatureUsers { get; set; }

        #endregion
    }
}
