using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Class feature user access repository
    /// </summary>
    public class FeatureUserAccessRepository : RepositoryBase, IFeatureUserAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        public ICollection<FeatureUserAccessDTO> GetCompaniesByFeatureId(long featureId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Join(ctx.Companies, f => f.CompanyId, c => c.CompID, (featureDetail, company) => new { FeatureComp = featureDetail, CompanyDetail = company }).Where(x => x.FeatureComp.FeatureId == featureId && x.FeatureComp.UserId == null).Select(x => new FeatureUserAccessDTO
                {
                    Id = x.FeatureComp.Id,
                    CompanyId = x.FeatureComp.CompanyId,
                    CompanyName = x.CompanyDetail.Name
                }).OrderBy(x => x.CompanyName).ToList();
            }
        }

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        public ICollection<FeatureUserAccessDTO> GetUsersByFeatureId(long featureId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Join(ctx.AppUsers, f => f.UserId, u => u.UserID, (featureDetail, user) => new { FeatureUser = featureDetail, User = user }).Join(ctx.Companies, u => u.User.CompID, c => c.CompID, (featuredetail, company) => new { FeatureDetail = featuredetail, Company = company }).Where(x => x.FeatureDetail.FeatureUser.FeatureId == featureId).Select(x => new FeatureUserAccessDTO
                {
                    Id = x.FeatureDetail.FeatureUser.Id,
                    CompanyId = x.FeatureDetail.User.CompID,
                    CompanyName = x.Company.Name,
                    UserId = x.FeatureDetail.FeatureUser.UserId,
                    UserName = x.FeatureDetail.User.FullName
                }).ToList();
            }
        }

        /// <summary>
        /// Deletes the feature access company or user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        public bool DeleteFeatureAccessCompanyOrUser(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.FeatureUserAccesses.FirstOrDefault(x => x.Id == id);
                if (content != null)
                {
                    ctx.FeatureUserAccesses.Remove(content);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccess">The feature user access.</param>
        /// <returns>Returns the status weather the given user data saved successfully or not</returns>
        public void SaveFeatureUserAccess(FeatureUserAccess featureUserAccess)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                featureUserAccess.CreatedDate = DateTime.Now;
                ctx.FeatureUserAccesses.Add(featureUserAccess);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the companies by feature identifier and company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns collection of featurecompanyaccess by given feature and company</returns>
        public ICollection<FeatureUserAccessDTO> GetCompaniesByFeatureIdAndCompanyId(long featureId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Join(ctx.Companies, f => f.CompanyId, c => c.CompID, (featureDetail, company) => new { FeatureComp = featureDetail, CompanyDetail = company }).Where(x => x.FeatureComp.FeatureId == featureId && x.FeatureComp.UserId == null && x.FeatureComp.CompanyId == companyId).Select(x => new FeatureUserAccessDTO
                {
                    Id = x.FeatureComp.Id,
                    CompanyId = x.FeatureComp.CompanyId,
                    CompanyName = x.CompanyDetail.Name
                }).OrderBy(x => x.CompanyName).ToList();
            }
        }

        /// <summary>
        /// Gets the users by feature identifier and company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns collection of featureuseraccess by given feature and company</returns>
        public ICollection<FeatureUserAccessDTO> GetUsersByFeatureIdAndCompanyId(long featureId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Join(ctx.AppUsers, f => f.UserId, u => u.UserID, (featureDetail, user) => new { FeatureUser = featureDetail, User = user }).Join(ctx.Companies, u => u.User.CompID, c => c.CompID, (featuredetail, company) => new { FeatureDetail = featuredetail, Company = company }).Where(x => x.FeatureDetail.FeatureUser.FeatureId == featureId && x.FeatureDetail.FeatureUser.CompanyId == companyId).Select(x => new FeatureUserAccessDTO
                {
                    Id = x.FeatureDetail.FeatureUser.Id,
                    CompanyId = x.FeatureDetail.User.CompID,
                    CompanyName = x.Company.Name,
                    UserId = x.FeatureDetail.FeatureUser.UserId,
                    UserName = x.FeatureDetail.User.FullName
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the users by feature identifier and user identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns collection of featureuseraccess by given feature and user</returns>
        public ICollection<FeatureUserAccessDTO> GetUsersByFeatureIdAndUserId(long featureId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Join(ctx.AppUsers, f => f.UserId, u => u.UserID, (featureDetail, user) => new { FeatureUser = featureDetail, User = user }).Join(ctx.Companies, u => u.User.CompID, c => c.CompID, (featuredetail, company) => new { FeatureDetail = featuredetail, Company = company }).Where(x => x.FeatureDetail.FeatureUser.FeatureId == featureId && x.FeatureDetail.FeatureUser.UserId == userId).Select(x => new FeatureUserAccessDTO
                {
                    Id = x.FeatureDetail.FeatureUser.Id,
                    CompanyId = x.FeatureDetail.User.CompID,
                    CompanyName = x.Company.Name,
                    UserId = x.FeatureDetail.FeatureUser.UserId,
                    UserName = x.FeatureDetail.User.FullName
                }).ToList();
            }
        }

        /// <summary>
        /// Deletes the feature company access by company identifiers.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteFeatureCompanyAndUserAccessByCompanyIds(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var featureUserData = ctx.FeatureUserAccesses.Where(x => companyIds.Contains(x.CompanyId));
                if (featureUserData.Any())
                {
                    foreach (var featureCompany in featureUserData)
                    {
                        ctx.FeatureUserAccesses.Remove(featureCompany);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the feature user access by user ids.
        /// </summary>
        /// <param name="userIds">The user identifiers.</param>
        public void DeleteFeatureUserAccessByUserIds(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var featureUserData = ctx.FeatureUserAccesses.Where(x => userIds.Contains((int)x.UserId));
                if (featureUserData.Any())
                {
                    foreach (var featureUser in featureUserData)
                    {
                        ctx.FeatureUserAccesses.Remove(featureUser);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether the specified company or user has access on specified feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// <c>true</c> if the specified company or user has access on specified feature; otherwise, <c>false</c>.
        /// </returns>
        public bool HasAccess(long featureId, int companyId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureUserAccesses.Count(x => x.FeatureId == featureId && (x.CompanyId == companyId && x.UserId.Equals(null) || x.CompanyId == companyId && x.UserId == userId)) > 0;
            }
        }
        #endregion
    }
}