using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company site access repository class.
    /// </summary>
    public class CompanySiteAccessRepository : RepositoryBase, ICompanySiteAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of company site access information based on company identifier.
        /// </returns>
        public ICollection<CompanySiteAccessDTO> GetCompanySiteAccessByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, c => c.SiteID, s => s.ID, (c, s) => new { C = c, S = s }).Where(x => x.C.CompID == companyId).Select(x => new CompanySiteAccessDTO
                {
                    SiteID = x.S.ID,
                    SiteName = x.S.Name,
                    ThemeColor = x.C.ThemeColor,
                    IsDefault = x.S.IsDefault,
                    SecondaryThemeColor = x.C.SecondaryThemeColor,
                    SecondaryThemeForeColor = x.C.SecondaryThemeForeColor,
                    SiteCode = x.S.Code

                }).OrderBy(o => o.SiteName).ToList();
            }
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub site access
        /// </returns>
        public ICollection<string> GetSubSiteAccess(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, c => c.SiteID, s => s.ID, (c, s) => new { C = c, S = s }).Where(x => x.C.CompID == companyId).Select(x => x.S.Code).ToList();
            }
        }

        /// <summary>
        /// Gets the accessible sites for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of accessible sites
        /// </returns>
        public ICollection<SiteInformationDTO> GetAccessibleSitesForUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses
                    .Join(ctx.Companies, csa => csa.CompID, c => c.CompID, (csa, c) => new { csa, c })
                    .Join(ctx.AppUsers, temp0 => temp0.c.CompID, u => u.CompID, (temp0, u) => new { temp0, u })
                    .Join(ctx.SiteInformations, temp1 => temp1.temp0.csa.SiteID, s => s.ID, (temp1, s) => new { temp1, s })
                    .Where(temp2 => temp2.temp1.u.UserID == userId)
                    .Select(temp2 => new SiteInformationDTO
                    {
                        ID = temp2.s.ID,
                        Name = temp2.s.Name,
                        Code = temp2.s.Code,
                        DefaultTheme = temp2.s.DefaultTheme,
                        IsDefault = temp2.s.IsDefault
                    })
                    .OrderBy(p => p.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the company site access data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company site access
        /// </returns>
        public ICollection<CompanySiteAccess> GetCompanySiteAccessData(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Where(c => c.CompID == companyId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Add(ICollection<CompanySiteAccess> companySiteAccesses, int companyId)
        {
            if (companySiteAccesses != null && companySiteAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var companySiteAccessItem in companySiteAccesses)
                    {
                        companySiteAccessItem.DateAdded = DateTime.Now;
                        companySiteAccessItem.CompID = companyId;
                        ctx.CompanySiteAccesses.Add(companySiteAccessItem);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Update(ICollection<CompanySiteAccess> companySiteAccesses, int companyId)
        {
            if (companySiteAccesses != null && companySiteAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var companySiteAccessItem in companySiteAccesses)
                    {
                        companySiteAccessItem.CompID = companyId;
                        var companySiteAccess = ctx.CompanySiteAccesses.FirstOrDefault(item => item.CompID == companySiteAccessItem.CompID && item.SiteID == companySiteAccessItem.SiteID);
                        if (companySiteAccess != null)
                        {
                            companySiteAccess.CompID = companySiteAccessItem.CompID;
                            companySiteAccess.SiteID = companySiteAccessItem.SiteID;
                            companySiteAccess.ThemeColor = companySiteAccessItem.ThemeColor;
                            companySiteAccess.SecondaryThemeColor = companySiteAccessItem.SecondaryThemeColor;
                            companySiteAccess.SecondaryThemeForeColor = companySiteAccessItem.SecondaryThemeForeColor;
                            companySiteAccess.LastModified = DateTime.Now;
                            ctx.SaveChanges();
                        }
                        else
                        {
                            companySiteAccessItem.DateAdded = DateTime.Now;
                            ctx.CompanySiteAccesses.Add(companySiteAccessItem);
                            ctx.SaveChanges();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Delete(ICollection<CompanySiteAccess> companySiteAccesses, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var subSiteIds = companySiteAccesses.Select(item => item.SiteID).ToList();
                var companySubSiteAccess = ctx.CompanySiteAccesses.Where(item => item.CompID == companyId && !subSiteIds.Contains(item.SiteID)).ToList();
                if (companySubSiteAccess.HasItem())
                {
                    foreach (CompanySiteAccess data in companySubSiteAccess)
                    {
                        ctx.CompanySiteAccesses.Remove(data);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the sub site access by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain sub site details for specific company
        /// </returns>
        public DataSet GetSubSiteAccessByCompany(int id)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT SiteInformation.Code,SiteInformation.ID AS SiteID FROM CompanySiteAccess INNER JOIN SiteInformation  ON SiteInformation.ID = CompanySiteAccess.SiteID ");
            sqlQuery.Append("WHERE CompanySiteAccess.CompID=@CompID ORDER BY SiteInformation.Name; ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", id);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <returns>
        /// Returns company ids.
        /// </returns>
        public ICollection<int> GetCompanyIds()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.GroupBy(x => x.CompID).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
            }
        }

        /// <summary>
        /// Determines whether has company site access the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        ///   <c>true</c> if has company site access the specified company identifier; otherwise, <c>false</c>.
        /// </returns>
        public bool HasCompanySiteAccess(int companyId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Count(c => c.CompID == companyId && c.SiteID == siteId) > 0;
            }
        }

        /// <summary>
        /// Determines whether company have multiple sub site access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// true instance indicate that company have multiple sub site access otherwise false
        /// </returns>
        public bool IsMultiSubSiteAccess(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, csa => csa.SiteID, siteInfo => siteInfo.ID, (csa, siteInfo) => new { C = csa, S = siteInfo }).Count(x => x.C.CompID == id) > 1;
            }
        }

        /// <summary>
        /// Gets the sub site access count.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns sub site access count
        /// </returns>
        public int GetSubSiteAccessCount(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, csa => csa.SiteID, siteInfo => siteInfo.ID, (csa, siteInfo) => new { C = csa, S = siteInfo }).Count(x => x.C.CompID == id);
            }
        }

        /// <summary>
        /// Gets the company site access by sub site code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company site access
        /// </returns>
        public CompanySiteAccessDTO GetCompanySiteAccessBySubSiteCode(int companyId, string subSiteCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, c => c.SiteID, s => s.ID, (c, s) => new { C = c, S = s }).Where(x => x.C.CompID == companyId && x.S.Code == subSiteCode).Select(x => new CompanySiteAccessDTO
                {
                    ThemeColor = x.C.ThemeColor,
                    SecondaryThemeColor = x.C.SecondaryThemeColor,
                    SecondaryThemeForeColor = x.C.SecondaryThemeForeColor
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub site access
        /// </returns>
        public ICollection<int> GetCompanySubSiteAccessId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySiteAccesses.Join(ctx.SiteInformations, c => c.SiteID, s => s.ID, (c, s) => new { C = c, S = s }).Where(x => x.C.CompID == companyId).Select(x => x.C.SiteID).ToList();
            }
        }

        #endregion
    }
}
