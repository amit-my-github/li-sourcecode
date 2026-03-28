using System;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// Company net promoter score data class
    /// </summary>
    public class CompanyNetPromoterScoreData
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
        /// Gets or sets the impression.
        /// </summary>
        /// <value>
        /// The impression.
        /// </value>
        public int Impressions { get; set; }

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public int Responses { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public short Score { get; set; }

        /// <summary>
        /// Gets or sets the response rate.
        /// </summary>
        /// <value>
        /// The response rate.
        /// </value>
        public double ResponseRate => Responses > 0 ? Math.Round((double)Responses * 100 / Impressions) : 0;

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the campaign date.
        /// </summary>
        /// <value>
        /// The campaign date.
        /// </value>
        public DateTime CampaignDate { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the feedback campaign identifier.
        /// </summary>
        /// <value>
        /// The feedback campaign identifier.
        /// </value>
        public long FeedbackCampaignId { get; set; }

        /// <summary>
        /// Gets or sets the triggered from.
        /// </summary>
        /// <value>
        /// The triggered from.
        /// </value>
        public string TriggeredFrom { get; set; }

        /// <summary>
        /// Gets or sets the tracking identifier.
        /// </summary>
        /// <value>
        /// The tracking identifier.
        /// </value>
        public string TrackingId { get; set; }

        #endregion
    }
}
