using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Share homepage template individual repository class
    /// </summary>
    public class ShareHomepageTemplateIndividualRepository : RepositoryBase, IShareHomepageTemplateIndividualRepository
    {
        /// <summary>
        /// Add share homepage template individual.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void AddShareHomepageTemplateIndividual(int homepageTemplateId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateIndividual = new ShareHomepageTemplateIndividual
                {
                    HomepageTemplateId = homepageTemplateId,
                    UserId = userId
                };
                ctx.ShareHomepageTemplateIndividuals.Add(homepageTemplateIndividual);
            }
        }

        /// <summary>
        /// Edits the share homepage template individual.
        /// </summary>
        /// <param name="shareHomepageTemplateIndividualsId">The share homepage template individuals identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void EditShareHomepageTemplateIndividual(int shareHomepageTemplateIndividualsId, int homepageTemplateId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = ctx.ShareHomepageTemplateIndividuals.SingleOrDefault(s => s.Id == shareHomepageTemplateIndividualsId);
                if (result == null) return;
                result.HomepageTemplateId = homepageTemplateId;
                result.UserId = userId;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the share homepage template individual.
        /// </summary>
        /// <param name="shareHomepageTemplateIndividualsId">The share homepage template individuals identifier.</param>
        public void DeleteShareHomepageTemplateIndividual(int shareHomepageTemplateIndividualsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = ctx.ShareHomepageTemplateIndividuals.SingleOrDefault(s => s.Id == shareHomepageTemplateIndividualsId);
                if (result == null) return;
                ctx.ShareHomepageTemplateIndividuals.Remove(result);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the shared homepage template individual user list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        public ICollection<int> GetSharedHomepageTemplateIndividualUserList(int homepageTemplateId)
        {
            DataSet dsUsers;
            var userIdList = new List<int>();
            var sqlQuery = "SELECT ShareHomepageTemplateIndividual.UserId FROM ShareHomepageTemplateIndividual ";
            sqlQuery += "WHERE HomepageTemplateId=@HomepageTemplateId ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateId);
                dsUsers = objDb.ExecuteDataSet(sqlQuery);
            }
            if (dsUsers != null && dsUsers.Tables[0].Rows.Count > 0)
            {
                userIdList.AddRange(from DataRow dr in dsUsers.Tables[0].Rows select Convert.ToInt32(dr["UserId"], CultureInfo.InvariantCulture));
            }
            return userIdList;
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM ShareHomepageTemplateIndividual WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM ShareHomepageTemplateIndividual WHERE UserId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }
    }
}
