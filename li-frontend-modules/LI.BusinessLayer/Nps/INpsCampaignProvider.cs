using LI.Model.BusinessModel.Nps;
using System.Collections.Generic;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps campaign provider.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsCampaignProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user nps campaigns.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of nps campaigns data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        ICollection<CampaignData> GetUserNpsCampaigns(NpsDashboardRequest request);

        #endregion
    }
}
