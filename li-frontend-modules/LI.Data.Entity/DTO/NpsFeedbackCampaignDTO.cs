using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Nps feedback campaign dto class
    /// </summary>
    /// <seealso cref="NpsFeedbackCampaign" />
    [Serializable]
    public class NpsFeedbackCampaignDTO : NpsFeedbackCampaign
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }
    }
}
