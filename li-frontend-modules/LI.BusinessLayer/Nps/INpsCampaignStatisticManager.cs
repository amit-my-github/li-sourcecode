using LI.Model.BusinessModel.Nps;
using System;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps campaign statistic manager.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsCampaignStatisticManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Delete the records from campaign date.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        void DeleteFromCampaignDate(DateTime campaignDate, int? companyId);

        /// <summary>
        /// Adds the NPS campaign statistic.
        /// </summary>
        /// <param name="campaignStatistic">The campaign statistic.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        void AddNpsCampaignStatistic(CompanyNetPromoterScoreData campaignStatistic);

        #endregion
    }
}
