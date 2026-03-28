using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Class feature role access repository
    /// </summary>
    public class FeatureRoleAccessRepository : RepositoryBase, IFeatureRoleAccessRepository
    {
        #region Methods

        /// <summary>
        /// Features the access roles list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns> Returns the list of roles accessing the given features</returns>
        public ICollection<FeatureRoleAccessDTO> GetRolesByFeatureId(long featureId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (ctx.FeatureRoleAccesses.Join(ctx.SecurityRoles, f => f.Role, r => r.Code, (featureDetail, role) => new { FeatureRole = featureDetail, Role = role }).GroupJoin(ctx.Companies, fRoles => fRoles.FeatureRole.CompanyId, c => c.CompID, (fRoles, companyRoles) => new { fRoles, companyRoles }).SelectMany(cRoles => cRoles.companyRoles.DefaultIfEmpty(), (cRoles, comprole) => new { cRoles, comprole }).Where(t => t.cRoles.fRoles.FeatureRole.FeatureId == featureId).Select(x => new FeatureRoleAccessDTO
                {
                    Id = x.cRoles.fRoles.FeatureRole.Id,
                    Role = x.cRoles.fRoles.FeatureRole.Role,
                    RoleName = x.cRoles.fRoles.Role.Name,
                    CompanyId = x.cRoles.fRoles.FeatureRole.CompanyId,
                    CompanyName = x.comprole.Name
                })).OrderBy(x => x.RoleName).ToList();
            }
        }

        /// <summary>
        /// Deletes the feature access role.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        public bool DeleteFeatureAccessRole(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.FeatureRoleAccesses.FirstOrDefault(x => x.Id == id);
                if (content != null)
                {
                    ctx.FeatureRoleAccesses.Remove(content);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Save the feature role access.
        /// </summary>
        /// <param name="featureRoleAccess">The feature role access.</param>
        public void SaveFeatureRoleAccess(FeatureRoleAccess featureRoleAccess)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.FeatureRoleAccesses.Add(featureRoleAccess);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Checks the feature role access already exist.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="role">The role.</param>
        /// <returns>Returns True if given feature role access already exist with respect to company id and role else false</returns>
        public bool CheckFeatureRoleAccessAlreadyExist(long featureId, int? companyId, string role)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return companyId.HasValue ? ctx.FeatureRoleAccesses.Any(x => x.FeatureId == featureId && x.Role == role && x.CompanyId == companyId) : ctx.FeatureRoleAccesses.Any(x => x.FeatureId == featureId && x.Role == role && x.CompanyId == null);
            }
        }

        /// <summary>
        /// Deletes the feature role access by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteFeatureRoleAccessByCompanyIds(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var featureRoleData = ctx.FeatureRoleAccesses.Where(x => companyIds.Contains((int)x.CompanyId));
                if (featureRoleData.Any())
                {
                    foreach (var featureRoleCompany in featureRoleData)
                    {
                        ctx.FeatureRoleAccesses.Remove(featureRoleCompany);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the roles by company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of roles for specified feature
        /// </returns>
        public ICollection<string> GetRolesByCompanyId(long featureId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.FeatureRoleAccesses.Where(item => item.FeatureId == featureId && (item.CompanyId.Equals(null) || item.CompanyId == companyId)).Select(item => item.Role).ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM FeatureRoleAccess WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}