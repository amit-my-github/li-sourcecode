using LI.Data.Framework;
using System.Linq;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Feedback campaign repository
    /// </summary>
    public class FeedbackCampaignRepository: RepositoryBase, IFeedbackCampaignRepository
    {
        #region Methods

        /// <summary>
        /// Gets the identifier by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Return feedback campaign id
        /// </returns>
        public long GetIdByCode(string code)
        {
            using (var objDb = new LegalIntelligenceEntitiesExtended())
            {
                return objDb.FeedbackCampaigns.Where(x => x.Code == code).Select(x=>x.Id).FirstOrDefault();
            }
        }

        #endregion
    }
}
