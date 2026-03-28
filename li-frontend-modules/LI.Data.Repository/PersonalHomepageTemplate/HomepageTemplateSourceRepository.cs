using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source repository class
    /// </summary>
    public class HomepageTemplateSourceRepository : RepositoryBase, IHomepageTemplateSourceRepository
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddHomepageTemplateSource(HomepageTemplateSource requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.HomepageTemplateSources.Add(requestData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteHomepageTemplateSource(int titleId, int homepageTemplateId, int siteId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateSourceItem = ctx.HomepageTemplateSources.Join(ctx.HomepageTemplates, source => source.HomepageTemplateId, template => template.Id, (source, template) => new { Source = source, Template = template }).Where(c => c.Source.TitleId == titleId && c.Source.HomepageTemplateId == homepageTemplateId && c.Source.SiteId == siteId && c.Template.CompanyId == companyId).Select(c => c.Source).FirstOrDefault();
                if (homepageTemplateSourceItem == null) return;
                ctx.HomepageTemplateSources.Remove(homepageTemplateSourceItem);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="titleIds">The title ids.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template source DTO list
        /// </returns>
        public ICollection<HomepageTemplateSourceDTO> GetHomepageTemplateSourceList(ICollection<int> titleIds, int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from pt in ctx.PublicationTitles
                        join hs in ctx.HomepageTemplateSources on pt.ID equals hs.TitleId
                        join si in ctx.SiteInformations on hs.SiteId equals si.ID
                        where titleIds.Contains(pt.ID) && pt.Status == "Y" && hs.HomepageTemplateId == homepageTemplateId
                        select new HomepageTemplateSourceDTO { Id = hs.Id, SourceName = pt.Name, TitleId = hs.TitleId, SiteId = hs.SiteId, SiteCode = si.Code }).ToList();
            }
        }

        /// <summary>
        /// Gets the title identifier by homepage template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of title id
        /// </returns>
        public ICollection<int> GetTitleIdByHomepageTemplateId(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateSources.Where(s => s.HomepageTemplateId == homepageTemplateId).Select(s => s.TitleId).ToList();
            }
        }

        /// <summary>
        /// Gets the homepage template source list by template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of HomepageTemplateSourceDTO
        /// </returns>
        public ICollection<HomepageTemplateSourceDTO> GetHomepageTemplateSourceListByTemplateId(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from hs in ctx.HomepageTemplateSources
                        where hs.HomepageTemplateId == homepageTemplateId
                        select new HomepageTemplateSourceDTO { SiteId = hs.SiteId, TitleId = hs.TitleId }).ToList();
            }
        }

        /// <summary>
        /// Gets the source count added on homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns source count from homepage template source table by homepage template id
        /// </returns>
        public int GetSourceCountAddedOnHomepageTemplate(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateSources.Count(item => item.HomepageTemplateId == homepageTemplateId);
            }
        }

        /// <summary>
        /// Determines whether source already exist in homepage template source table.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if source already exist else return false
        /// </returns>
        public bool IsSourceAlreadyExist(HomepageTemplateSource requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateSources.Any(item => item.TitleId == requestData.TitleId && item.HomepageTemplateId == requestData.HomepageTemplateId && item.SiteId == requestData.SiteId);
            }
        }
        
        /// <summary>
        /// Gets the title ids.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns title ids.
        /// </returns>
        public ICollection<int> GetTitleIds(int homepageTemplateId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateSources.Where(item => item.HomepageTemplateId == homepageTemplateId && item.SiteId == siteId).Select(item => item.TitleId).ToList();
            }
        }

        /// <summary>
        /// Gets the titles information.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns titles information
        /// </returns>
        public ICollection<HomepageTemplateSourceDTO> GetTitlesInformation(int homepageTemplateId, int companyId)
        {
            List<HomepageTemplateSourceDTO> response;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                response = (from hts in ctx.HomepageTemplateSources
                            join si in ctx.SiteInformations on hts.SiteId equals si.ID
                            join t in ctx.HomepageTemplates on hts.HomepageTemplateId equals t.Id
                            where hts.HomepageTemplateId == homepageTemplateId && t.CompanyId == companyId
                            select new HomepageTemplateSourceDTO { Id = hts.Id, TitleId = hts.TitleId, SiteCode = si.Code, SiteId = hts.SiteId }).ToList();
            }
            return response;
        }

        /// <summary>
        /// Deletes by company identifier.HomepageTemplateSource
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateSource WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
