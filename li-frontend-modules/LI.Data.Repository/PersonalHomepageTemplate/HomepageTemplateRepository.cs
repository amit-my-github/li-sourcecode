using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template repository class
    /// </summary>
    public class HomepageTemplateRepository : RepositoryBase, IHomepageTemplateRepository
    {
        #region Methods

        /// <summary>
        /// Gets the homepage template list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of homepage template for particular company
        /// </returns>
        public ICollection<HomepageTemplateDTO> GetHomepageTemplateListByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from homepageTemplate in ctx.HomepageTemplates
                        where homepageTemplate.CompanyId.Equals(companyId)
                        select new HomepageTemplateDTO
                        {
                            Id = homepageTemplate.Id,
                            TemplateName = homepageTemplate.TemplateName,
                            SharingType = homepageTemplate.SharingType,
                            CompanyId = homepageTemplate.CompanyId,
                            IsShowThreeColumnsOnPhp = homepageTemplate.IsShowThreeColumnsOnPhp
                        }).OrderByDescending(x => x.SharingType).ThenBy(x => x.TemplateName).ToList();
            }
        }

        /// <summary>
        /// Determines whether it is three column layout on PHP.
        /// </summary>
        /// <param name="id">The template id.</param>
        /// <returns>
        ///   <c>true</c> if  it is three column layout on PHP by user identifier; otherwise, <c>false</c>.
        /// </returns>
        public bool IsThreeColumnLayoutOnPhpByTemplateId(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplates.Where(item => item.Id == id).Select(item => item.IsShowThreeColumnsOnPhp).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the homepage template details.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return homepage template dto class
        /// </returns>
        public HomepageTemplateDTO GetHomepageTemplateDetails(int homepageTemplateId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from homepageTemplate in ctx.HomepageTemplates where homepageTemplate.Id == homepageTemplateId && homepageTemplate.CompanyId == companyId select new HomepageTemplateDTO { Id = homepageTemplate.Id, TemplateName = homepageTemplate.TemplateName, SharingType = homepageTemplate.SharingType, CompanyId = homepageTemplate.CompanyId, IsShowThreeColumnsOnPhp = homepageTemplate.IsShowThreeColumnsOnPhp }).SingleOrDefault();
            }
        }

        /// <summary>
        /// Checks the homepage template exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="templateName">Name of the template.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return true if template exist else return false
        /// </returns>
        public bool CheckHomepageTemplateExist(int companyId, string templateName, int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
                {
                    return ctx.HomepageTemplates.Count(s => s.TemplateName == templateName && s.CompanyId == companyId && s.Id != homepageTemplateId.Value) > 0;
                }
                return ctx.HomepageTemplates.Count(s => s.TemplateName == templateName && s.CompanyId == companyId) > 0;
            }
        }

        /// <summary>
        /// Determines whether template exist in company id or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if template id exist in same company else return false
        /// </returns>
        public bool IsValidTemplate(int companyId, int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplates.Count(s => s.Id == homepageTemplateId && s.CompanyId == companyId) > 0;
            }
        }

        /// <summary>
        /// Checks the company sharing template already exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if company sharing type template already exist by company id
        /// </returns>
        public bool CheckCompanySharingTemplateAlreadyExist(int companyId, int sharingType, int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
                {
                    return ctx.HomepageTemplates.Count(h => h.CompanyId == companyId && h.SharingType == sharingType && h.Id != homepageTemplateId.Value) > 0;
                }
                return ctx.HomepageTemplates.Count(h => h.CompanyId == companyId && h.SharingType == sharingType) > 0;
            }
        }

        /// <summary>
        /// Adds the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return homepage template id
        /// </returns>
        public int AddHomepageTemplate(HomepageTemplate requestData)
        {
            int homepageTemplateId;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.HomepageTemplates.Add(requestData);
                ctx.SaveChanges();
                homepageTemplateId = requestData.Id;
            }
            return homepageTemplateId;
        }

        /// <summary>
        /// Edits the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void EditHomepageTemplate(HomepageTemplate requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplate = ctx.HomepageTemplates.SingleOrDefault(s => s.Id == requestData.Id);
                if (homepageTemplate == null) return;
                homepageTemplate.TemplateName = requestData.TemplateName;
                homepageTemplate.SharingType = requestData.SharingType;
                homepageTemplate.CompanyId = requestData.CompanyId;
                homepageTemplate.IsShowThreeColumnsOnPhp = requestData.IsShowThreeColumnsOnPhp;
                homepageTemplate.DateModified = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Delete homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void DeleteHomepageTemplate(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                RemoveShareHomepageTemplateIndividual(homepageTemplateId);
                RemoveShareHomepageTemplateDepartment(homepageTemplateId);
                DeleteHomepageTemplateAwareness(homepageTemplateId);
                DeleteHomepageTemplateDossier(homepageTemplateId);
                DeleteHomepageTemplateSource(homepageTemplateId);
                DeleteHomepageTemplateRssLink(homepageTemplateId);
                DeleteHomepageTemplateCustomLink(homepageTemplateId);
                DeleteHomepageTemplateWidgetPosition(homepageTemplateId);

                var homepageTemplate = ctx.HomepageTemplates.SingleOrDefault(s => s.Id == homepageTemplateId);
                if (homepageTemplate == null) return;
                ctx.HomepageTemplates.Remove(homepageTemplate);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template widget position.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateWidgetPosition(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageWidgetPositionsList = ctx.TemplateWidgetPositions.Where(s => s.TemplateId == homepageTemplateId).ToList();
                if (homepageWidgetPositionsList.Count <= 0) return;
                foreach (var homepageWidgetPositions in homepageWidgetPositionsList)
                {
                    ctx.TemplateWidgetPositions.Remove(homepageWidgetPositions);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateAwareness(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateAwarenessList = ctx.HomepageTemplateAwarenesses.Where(s => s.HomepageTemplateId == homepageTemplateId).ToList();
                if (homepageTemplateAwarenessList.Count <= 0) return;
                foreach (var homepageTemplateAwareness in homepageTemplateAwarenessList)
                {
                    ctx.HomepageTemplateAwarenesses.Remove(homepageTemplateAwareness);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateDossier(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateDossierList = ctx.HomepageTemplateDossiers.Where(s => s.HomepageTemplateId == homepageTemplateId).ToList();
                if (homepageTemplateDossierList.Count <= 0) return;
                foreach (var homepageTemplateDossier in homepageTemplateDossierList)
                {
                    ctx.HomepageTemplateDossiers.Remove(homepageTemplateDossier);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateSource(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateSourceList = ctx.HomepageTemplateSources.Where(s => s.HomepageTemplateId == homepageTemplateId).ToList();
                if (homepageTemplateSourceList.Count <= 0) return;
                foreach (var homepageTemplateSource in homepageTemplateSourceList)
                {
                    ctx.HomepageTemplateSources.Remove(homepageTemplateSource);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the individual user to homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddIndividualUserToHomepageTemplate(ICollection<ShareHomepageTemplateIndividual> requestData)
        {
            if (requestData == null || requestData.Count <= 0) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var shareHomepageTemplateIndividual in requestData)
                {
                    ctx.ShareHomepageTemplateIndividuals.Add(shareHomepageTemplateIndividual);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the department to homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddDepartmentToHomepageTemplate(ICollection<ShareHomepageTemplateDepartment> requestData)
        {
            if (requestData == null || requestData.Count <= 0) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var shareHomepageTemplateDepartment in requestData)
                {
                    ctx.ShareHomepageTemplateDepartments.Add(shareHomepageTemplateDepartment);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the assigned share homepage template individual list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return already assigned userid list
        /// </returns>
        public ICollection<int> GetAssignedShareHomepageTemplateIndividualList(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ShareHomepageTemplateIndividuals.Where(s => s.HomepageTemplateId == homepageTemplateId).Select(s => s.UserId).ToList();
            }
        }

        /// <summary>
        /// Removes the individual sharing for homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void RemoveIndividualSharingForHomepageTemplate(ICollection<ShareHomepageTemplateIndividual> requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var shareHomepageTemplateIndividual in requestData)
                {
                    var templateUser = ctx.ShareHomepageTemplateIndividuals.SingleOrDefault(s => s.UserId == shareHomepageTemplateIndividual.UserId && s.HomepageTemplateId == shareHomepageTemplateIndividual.HomepageTemplateId);
                    if (templateUser != null)
                        ctx.ShareHomepageTemplateIndividuals.Remove(templateUser);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the assigned share homepage template department list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return allready assigned department list 
        /// </returns>
        public ICollection<string> GetAssignedShareHomepageTemplateDepartmentList(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ShareHomepageTemplateDepartments.Where(s => s.HomepageTemplateId == homepageTemplateId).Select(s => s.DepartmentName).ToList();
            }
        }

        /// <summary>
        /// Removes the department sharing for homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void RemoveDepartmentSharingForHomepageTemplate(ICollection<ShareHomepageTemplateDepartment> requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var shareHomepageTemplateDepartment in requestData)
                {
                    var templateDepartment = ctx.ShareHomepageTemplateDepartments.SingleOrDefault(s => s.DepartmentName == shareHomepageTemplateDepartment.DepartmentName && s.HomepageTemplateId == shareHomepageTemplateDepartment.HomepageTemplateId);
                    if (templateDepartment != null)
                        ctx.ShareHomepageTemplateDepartments.Remove(templateDepartment);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Removes the share homepage template department.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void RemoveShareHomepageTemplateDepartment(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareHomepageTemplateDepartmentList = ctx.ShareHomepageTemplateDepartments.Where(d => d.HomepageTemplateId == homepageTemplateId).ToList();
                if (shareHomepageTemplateDepartmentList.Count > 0)
                {
                    foreach (var shareHomepageTemplateDepartment in shareHomepageTemplateDepartmentList)
                    {
                        ctx.ShareHomepageTemplateDepartments.Remove(shareHomepageTemplateDepartment);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Removes the share homepage template individual.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void RemoveShareHomepageTemplateIndividual(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareHomepageTemplateIndividualList = ctx.ShareHomepageTemplateIndividuals.Where(d => d.HomepageTemplateId == homepageTemplateId).ToList();
                if (shareHomepageTemplateIndividualList.Count > 0)
                {
                    foreach (var shareHomepageTemplateindividual in shareHomepageTemplateIndividualList)
                    {
                        ctx.ShareHomepageTemplateIndividuals.Remove(shareHomepageTemplateindividual);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage template individual user list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of appuser dto class
        /// </returns>
        public ICollection<AppUserDTO> GetHomepageTemplateIndividualUserList(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from homepageTemplate in ctx.ShareHomepageTemplateIndividuals
                        join user in ctx.AppUsers on homepageTemplate.UserId equals user.UserID
                        where homepageTemplate.HomepageTemplateId.Equals(homepageTemplateId)
                        select new AppUserDTO
                        {
                            UserID = user.UserID,
                            FullName = user.FullName
                        }).OrderBy(x => x.FullName).ToList();
            }
        }

        /// <summary>
        /// Gets the type of the homepage template data by company identifier and sharing.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companySharingType">Type of the company sharing.</param>
        /// <returns>
        /// Returns dataset with homepage template id and priority
        /// </returns>
        public DataSet GetHomepageTemplateDataByCompanyIdAndSharingType(int companyId, int companySharingType)
        {
            DataSet dsTemplate;
            var sqlQuery = "WITH CTE_Template (HomepageTemplateId) AS ( SELECT Id FROM HomepageTemplate WHERE CompanyId=@CompanyId ) ";
            sqlQuery += "SELECT HomepageTemplateId,Priority FROM ( ";
            sqlQuery += "SELECT HomepageTemplateId,1 as Priority FROM ShareHomepageTemplateIndividual WHERE HomepageTemplateId IN (SELECT HomepageTemplateId FROM CTE_Template) ";
            sqlQuery += "UNION SELECT HomepageTemplateId,2 as Priority FROM ShareHomepageTemplateDepartment WHERE HomepageTemplateId IN (SELECT HomepageTemplateId FROM CTE_Template) ";
            sqlQuery += "UNION SELECT Id,3 as Priority FROM HomepageTemplate where SharingType=@CompanySharingType and CompanyId=@CompanyId) AS T ORDER BY T.Priority";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@CompanySharingType", companySharingType);
                dsTemplate = objDb.ExecuteDataSet(sqlQuery);
            }
            return dsTemplate;
        }

        /// <summary>
        /// Deletes the by company source identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteTemplateSourceByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE from HomepageTemplateSource where HomepageTemplateID in(select ID from HomepageTemplate where CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the template source by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteTemplateSourceByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from HomepageTemplateSource where HomepageTemplateID in(select ID from HomepageTemplate where CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE HomepageTemplate where CompanyId IN(select CompID from AppUser where UserID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplates = ctx.HomepageTemplates.Where(x => companyIds.Contains(x.CompanyId));
                if (homepageTemplates.Any())
                {
                    foreach (var homepageTemplate in homepageTemplates)
                    {
                        ctx.HomepageTemplates.Remove(homepageTemplate);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the homepage template RssLink.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateRssLink(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateRssList = ctx.HomepageTemplateRssFeeds.Where(s => s.HomepageTemplateId == homepageTemplateId).ToList();
                if (homepageTemplateRssList.Count <= 0) return;
                foreach (var homepageTemplateRss in homepageTemplateRssList)
                {
                    ctx.HomepageTemplateRssFeeds.Remove(homepageTemplateRss);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template Custom link.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private static void DeleteHomepageTemplateCustomLink(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateCustomList = ctx.HomepageTemplateCustomLinks.Where(s => s.HomepageTemplateId == homepageTemplateId).ToList();
                if (homepageTemplateCustomList.Count <= 0) return;
                foreach (var homepageTemplateCustomLink in homepageTemplateCustomList)
                {
                    ctx.HomepageTemplateCustomLinks.Remove(homepageTemplateCustomLink);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the template preference.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        public HomepageTemplate GetTemplatePreference(int templateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplates.FirstOrDefault(x => x.Id == templateId);
            }
        }

        /// <summary>
        /// Gets the type of the priority by company identifier home page template identifier sharing.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the company sharing.</param>
        /// <param name="homepageTemplateId">The home page template identifier.</param>
        /// <returns>
        /// Return priority
        /// </returns>
        public DataSet GetPriority(int companyId, int sharingType, int homepageTemplateId)
        {
            DataSet dsTemplate;
            var sqlQuery = "SELECT Priority FROM ( ";
            sqlQuery += "SELECT 1 as Priority FROM ShareHomepageTemplateIndividual join HomepageTemplate on ShareHomepageTemplateIndividual.HomepageTemplateId = HomepageTemplate.id WHERE HomepageTemplateId=@HomePageTemplateId and SharingType=@SharingType ";
            sqlQuery += "UNION SELECT 2 as Priority FROM ShareHomepageTemplateDepartment join HomepageTemplate on ShareHomepageTemplateDepartment.HomepageTemplateId = HomepageTemplate.id WHERE HomepageTemplateId =@HomePageTemplateId and SharingType=@SharingType ";
            sqlQuery += "UNION SELECT 3 as Priority FROM HomepageTemplate where SharingType="+ SharingTypes.Company.ToString(CultureInfo.InvariantCulture) + " and id=@HomePageTemplateId and CompanyId=@CompanyId) AS T ORDER BY T.Priority";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SharingType", sharingType);
                objDb.AddParameter("@HomePageTemplateId", homepageTemplateId);
                dsTemplate = objDb.ExecuteDataSet(sqlQuery);
            }
            return dsTemplate;
        }

        #endregion
    }
}
