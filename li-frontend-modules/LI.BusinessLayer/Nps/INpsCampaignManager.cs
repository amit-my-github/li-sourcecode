using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the Nps campaign manager.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsCampaignManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Delete the records from campaign date.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        void DeleteFromCampaignDate(DateTime campaignDate, int? companyId);

        /// <summary>
        /// Creates the jira issue.
        /// </summary>
        /// <param name="npsCampaignsData">The Nps campaigns data.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        void CreateJiraIssue(ICollection<CampaignData> npsCampaignsData);

        /// <summary>
        /// Adds the NPS campaign.
        /// </summary>
        /// <param name="npsCampaign">The NPS campaign.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        void AddNpsCampaign(CampaignData npsCampaign);

        #endregion
    }
}
