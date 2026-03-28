using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Custom link repository class
    /// </summary>
    public class HomepageTemplateCustomLinkRepository : RepositoryBase, IHomepageTemplateCustomLinkRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified homepage custom link.
        /// </summary>
        /// <param name="homepageCustomLink">The homepage custom link.</param>
        public void Save(HomepageTemplateCustomLink homepageCustomLink)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageCustomLink != null)
                {
                    ctx.HomepageTemplateCustomLinks.Add(homepageCustomLink);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the count by template id identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The user identifier.</param>
        /// <returns>Returns the total number of custom links saved with respect to the user identifier</returns>
        public int GetCountByTemplateId(int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateCustomLinks.Count(item => item.HomepageTemplateId == homepageTemplateId);
            }
        }

        /// <summary>
        /// Gets the homepage template Custom link list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        public ICollection<HomepageTemplateCustomLinkDTO> GetCustomLinks(int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var responseData = new List<HomepageTemplateCustomLinkDTO>();
                var customLinkFilters = (from hta in ctx.HomepageTemplateCustomLinks
                                         where hta.HomepageTemplateId == homepageTemplateId
                                         select new HomepageTemplateCustomLinkDTO { Id = hta.Id , HomepageTemplateId = hta.HomepageTemplateId, Name = hta.Name,Url = hta.Url }).ToList();
                if (customLinkFilters.Count > 0)
                {
                    responseData.AddRange(customLinkFilters.Select(item => new HomepageTemplateCustomLinkDTO {Id=item.Id,HomepageTemplateId = item.HomepageTemplateId, Name = item.Name,Url = item.Url}));
                }
                return responseData;
            }
        }

        /// <summary>
        /// Deletes the homepage template custom link.
        /// </summary>
        /// <param name="id">The homepage template custom link identifier.</param>
        public void Delete(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateCustomLinkItem = ctx.HomepageTemplateCustomLinks.FirstOrDefault(c => c.Id == id);
                if (homepageTemplateCustomLinkItem == null) return;
                ctx.HomepageTemplateCustomLinks.Remove(homepageTemplateCustomLinkItem);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateCustomLink WHERE HomepageTemplateId  IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateCustomLink WHERE HomepageTemplateId  IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
