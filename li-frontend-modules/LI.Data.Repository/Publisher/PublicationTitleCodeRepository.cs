using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publication title code repository class
    /// </summary>
    public class PublicationTitleCodeRepository : RepositoryBase, IPublicationTitleCodeRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publication title codes by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns publication title codes
        /// </returns>
        public DataSet GetPublicationTitleCodesByCompanyId(int companyId, int publisherId)
        {
            var query = new StringBuilder();
            query.Append("SELECT PTC.PublicationTitleId,PTC.ExternalCode FROM PublicationTitleCodes AS PTC ");
            query.Append("INNER JOIN PublicationTitles AS PT ON PT.ID = PTC.PublicationTitleId WHERE PT.Status='Y' AND PT.PublisherId=@PublisherId AND PT.AccessCodeId IN  ");
            query.Append("(SELECT DISTINCT AccessCodeId FROM VW_AccessRightsWithContract WHERE UserId IS NULL AND CompId=@CompanyId)  ");
            query.Append("AND PTC.IsPrimary = 1 ORDER BY PT.DisplayCode; ");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@PublisherId", publisherId);
                objDd.AddParameter("@CompanyId", companyId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publisher code mapping.
        /// </summary>
        /// <returns>
        /// Returns all publication title codes
        /// </returns>
        public ICollection<PublicationTitleDTO> GetPublisherCodeMapping()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicationTitles.Join(ctx.PublicationTitleCodes, pt => pt.ID, ptc => ptc.PublicationTitleId, (pt, ptc) => new { PT = pt, PTC = ptc }).Select(c => new PublicationTitleDTO { ID = c.PT.ID, Name = c.PT.Name, Displaycode = c.PT.Displaycode, AccessCodeID = c.PT.AccessCodeID, ExternalCode = c.PTC.ExternalCode }).ToList();
            }
        }

        /// <summary>
        /// Gets the publication title external codes.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        /// <returns>Publication title external codes</returns>
        public Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodes(ICollection<long> publicationTitleIds)
        {
            var publicationTitleExternalCodes = new Dictionary<long, ICollection<string>>();
            if (publicationTitleIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var externalCodeGroups = ctx.PublicationTitleCodes.Where(x => publicationTitleIds.Contains(x.PublicationTitleId)).Select(x => new { x.PublicationTitleId, x.ExternalCode }).GroupBy(x => x.PublicationTitleId);
                    foreach (var externalCodeGroup in externalCodeGroups)
                    {
                        publicationTitleExternalCodes.Add(externalCodeGroup.Key, externalCodeGroup.Select(x => x.ExternalCode).Distinct().ToList());
                    }
                }
            }
            return publicationTitleExternalCodes;
        }

        #endregion
    }
}
