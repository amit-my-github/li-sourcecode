namespace LI.Model.BusinessModel.Nps.ApiModel
{
    /// <summary>
    /// Net promoter score class
    /// </summary>
    public class NetPromoterScore
    {
        #region Properties

        /// <summary>
        /// Gets or sets the promoters.
        /// </summary>
        /// <value>
        /// The promoters.
        /// </value>
        public short Promoters { get; set; }

        /// <summary>
        /// Gets or sets the passives.
        /// </summary>
        /// <value>
        /// The passives.
        /// </value>
        public short Passives { get; set; }

        /// <summary>
        /// Gets or sets the detractors.
        /// </summary>
        /// <value>
        /// The detractors.
        /// </value>
        public short Detractors { get; set; }

        /// <summary>
        /// Gets or sets the NPS.
        /// </summary>
        /// <value>
        /// The NPS.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public short Nps { get; set; }

        /// <summary>
        /// Gets or sets the total score.
        /// </summary>
        /// <value>
        /// The total score.
        /// </value>
        public int TotalScore { get; set; }

        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public string Year { get; set; }

        /// <summary>
        /// Gets or sets the impression.
        /// </summary>
        /// <value>
        /// The impression.
        /// </value>
        public int Impression { get; set; }

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public int Response { get; set; }

        /// <summary>
        /// Gets or sets the detractor share.
        /// </summary>
        /// <value>
        /// The detractor share.
        /// </value>
        public double DetractorShare { get; set; }

        /// <summary>
        /// Gets or sets the promoter share.
        /// </summary>
        /// <value>
        /// The promoter share.
        /// </value>
        public double PromoterShare { get; set; }

        #endregion
    }
}
