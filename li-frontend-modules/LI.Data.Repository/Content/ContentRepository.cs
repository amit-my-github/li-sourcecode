using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Content repository class
    /// </summary>
    public class ContentRepository : RepositoryBase, IContentRepository
    {
        #region Method

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <returns>
        /// Returns contents
        /// </returns>
        public ICollection<ContentDTO> GetContents()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Contents.Select(item => new ContentDTO { ID = item.ID, Content1 = item.Content1, Name = item.Name, SiteID = item.SiteID, CultureCode = item.CultureCode }).ToList();
            }
        }

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="startOffset">The start page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns contents
        /// </returns>
        public List<ContentDTO> GetContents(int startOffset, int pageSize, int? subSiteId, string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = subSiteId.HasValue ? ctx.Contents.Where(item => item.SiteID == subSiteId.Value && item.CultureCode == cultureCode) : ctx.Contents.Where(item => item.SiteID.Equals(null) && item.CultureCode == cultureCode);
                return query.Select(item => new ContentDTO { ID = item.ID, Content1 = item.Content1, Description = item.Description, Name = item.Name, CultureCode = item.CultureCode, SiteID = item.SiteID }).OrderBy(m => m.Name).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Saves the specified content data.
        /// </summary>
        /// <param name="contentData">The content data.</param>
        public void Save(Entity.Content contentData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (contentData.ID > 0)
                {
                    var contentRecord = ctx.Contents.FirstOrDefault(m => m.ID == contentData.ID);
                    if (contentRecord != null)
                    {
                        contentRecord.Name = contentData.Name;
                        contentRecord.Content1 = contentData.Content1;
                        contentRecord.Description = contentData.Description;
                        contentRecord.SiteID = contentData.SiteID;
                        contentRecord.CultureCode = contentData.CultureCode;
                        ctx.SaveChanges();
                    }
                }
                else
                {
                    ctx.Contents.Add(contentData);
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Content
        /// </returns>
        public ContentDTO GetContent(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Contents.Where(item => item.ID == id).Select(item => new ContentDTO { ID = item.ID, Content1 = item.Content1, Description = item.Description, Name = item.Name, SiteID = item.SiteID, CultureCode = item.CultureCode }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the specified content identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Delete(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.Contents.FirstOrDefault(c => c.ID == id);
                if (content != null)
                {
                    ctx.Contents.Remove(content);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified text content is exist.
        /// </summary>
        /// <param name="contentData">The content data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        public bool IsContentExist(Entity.Content contentData)
        {
            var returnValue = false;
            if (contentData != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var content = ctx.Contents.Where(c => c.Name == contentData.Name.Trim());
                    if (contentData.SiteID.HasValue && contentData.SiteID.Value > 0)
                    {
                        content = content.Where(a => a.SiteID == contentData.SiteID && a.CultureCode == contentData.CultureCode);
                    }
                    else
                    {
                        content = content.Where(a => a.SiteID.Equals(null) && a.CultureCode.Equals(contentData.CultureCode));
                    }
                    if (contentData.ID != 0)
                    {
                        content = content.Where(a => a.ID != contentData.ID);
                    }
                    var count = content.Select(a => a.ID).Count();
                    returnValue = count > 0;
                }
            }
            return returnValue;
        }

        /// <summary>
        /// Totals the record.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode"></param>
        /// <returns>
        /// Returns total
        /// </returns>
        public int TotalRecord(int? subSiteId, string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = subSiteId.HasValue ? ctx.Contents.Where(item => item.SiteID == subSiteId.Value && item.CultureCode == cultureCode) : ctx.Contents.Where(item => item.SiteID.Equals(null) && item.CultureCode == cultureCode);
                return query.Count();
            }
        }

        #endregion
    }
}
