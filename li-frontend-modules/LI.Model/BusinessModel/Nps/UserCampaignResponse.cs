using System.Collections.Generic;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// User campaign response class
    /// </summary>
    public class UserCampaignResponse
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCampaignResponse"/> class.
        /// </summary>
        public UserCampaignResponse()
        {
            Campaigns = new List<CampaignData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        public int TotalRecords { get; set; }

        /// <summary>
        /// Gets or sets the campaigns.
        /// </summary>
        /// <value>
        /// The campaigns.
        /// </value>
        public ICollection<CampaignData> Campaigns { get; }

        #endregion
    }
}
