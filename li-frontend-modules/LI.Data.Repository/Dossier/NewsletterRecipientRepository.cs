using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier repository class
    /// </summary>
    public class NewsletterRecipientRepository : RepositoryBase, INewsletterRecipientRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-newsletter recipient access
        /// Delete NewsletterRecipient
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if successfully deleted data else false.
        /// </returns>
        public bool Delete(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsletterRecipients = ctx.NewsletterRecipients.Where(c => c.UserID == userId);
                if (newsletterRecipients.Any())
                {
                    ctx.NewsletterRecipients.RemoveRange(newsletterRecipients);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the newsletter recipient by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void DeleteByDepartment(int userId, string department)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Delete from NewsletterRecipient where userid=@UserID and dossierid in ");
            sqlQuery.Append(" (select dossierid from NewsletterRecipientDept where departmentname=@DepartmentName)");
            sqlQuery.Append(" and AddedFrom=@AddedFrom");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "D", DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the newsletter recipient access for new user.
        /// A new employee is created in a company
        /// Get all company/department newsletter recipient of the company - to give access rights to new user
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void AdjustNewsletterRecipientAccessForNewUser(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append(" SELECT distinct d.DossierID, @UserID, 'C' AS AddedFrom  FROM NewsletterRecipient d,appuser a ");
            sqlQueryPart.Append(" WHERE d.userid = a.userid AND a.compid = @CompID and d.AddedFrom= @AddedFrom AND d.userid <> @UserID ");
            sqlQueryPart.Append(" UNION ");
            sqlQueryPart.Append(" SELECT distinct d.DossierID, @UserID, 'D' AS AddedFrom FROM NewsletterRecipient d,appuser a,NewsletterRecipientDept sdd ");
            sqlQueryPart.Append(" WHERE d.userid = a.userid And d.DossierID = sdd.dossierid And a.compid = @CompID ");
            sqlQueryPart.Append(" AND sdd.departmentname = @DepartmentName AND d.userid <> @UserID");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" Insert into NewsletterRecipient(DossierID,UserID,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "C", DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the newsletter recipient access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-newsletter recipient of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void AdjustNewsletterRecipientAccessMoveToAnotherCompany(int companyId, int userId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append(" SELECT distinct d.dossierid, @UserID, 'C' AS AddedFrom FROM NewsletterRecipient d,appuser a WHERE d.userid = a.userid AND a.compid = @CompID AND d.AddedFrom = @AddedFrom AND d.userid <> @UserID ");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" Insert into NewsletterRecipient(DossierID,UserID,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@AddedFrom", "C", DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the newsletter recipient access edit with move.
        /// Employee is moved to another department of the same company
        /// Add new access for all department newsletter recipient of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void AdjustNewsletterRecipientAccessMoveToAnotherDepartment(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("SELECT distinct d.dossierid, @UserID, 'D' AS AddedFrom FROM NewsletterRecipient d,appuser a,NewsletterRecipientDept sdd ");
            sqlQueryPart.Append(" WHERE d.userid = a.userid And d.dossierid = sdd.dossierid ");
            sqlQueryPart.Append(" AND a.compid = @CompID AND sdd.departmentname = @DepartmentName ");
            sqlQueryPart.Append(" AND d.userid <> @UserID ");
            sqlQueryPart.Append(" AND d.id NOT IN( SELECT dossierid FROM NewsletterRecipient WHERE userid = @UserID ) ");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Insert into NewsletterRecipient(DossierID,UserID,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Saves the external recipient.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void SaveExternalRecipient(long dossierId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recipient = new NewsletterRecipient
                {
                    UserID = userId,
                    DossierID = dossierId,
                    AddedFrom = DossierSharingAddedFromType.External
                };
                ctx.NewsletterRecipients.Add(recipient);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether specified recipient exist or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newsletterId"></param>
        /// <returns>
        /// Returns true if recipient exists otherwise false
        /// </returns>
        public bool IsRecipientExist(int userId, long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
               return ctx.NewsletterRecipients.Count(item => item.UserID == userId && item.DossierID == newsletterId && item.AddedFrom != "R") > 0;
            }
        }

        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns recipient userids
        /// </returns>
        public ICollection<int> GetExternalRecipients(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsletterRecipients.Where(item => item.DossierID == newsletterId && item.AddedFrom == DossierSharingAddedFromType.External).Select(item => item.UserID).ToList();
            }
        }

        /// <summary>
        /// Deletes the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userIds">The user ids.</param>
        public void DeleteExternalRecipients(long newsletterId, ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var deleteRecipients = ctx.NewsletterRecipients.Where(item => item.DossierID == newsletterId && userIds.Contains(item.UserID) && item.AddedFrom == DossierSharingAddedFromType.External);
                foreach (var newsletterRecipient in deleteRecipients)
                {
                    ctx.NewsletterRecipients.Remove(newsletterRecipient);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the external recipient email addresses.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns email addresses of recipient
        /// </returns>
        public ICollection<string> GetExternalRecipientEmailAddresses(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsletterRecipients.Join(ctx.AppUsers, recipient => recipient.UserID, user => user.UserID, (recipient, user) => new { NewsletterRecipient = recipient, User = user }).Where(item => item.NewsletterRecipient.DossierID == newsletterId && item.NewsletterRecipient.AddedFrom == DossierSharingAddedFromType.External).Select(item => item.User.Email).ToList();
            }
        }

        /// <summary>
        /// Gets the recipient count.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>Returns count of recipients</returns>
        public int GetRecipientCount(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsletterRegisteredRecipients =  ctx.NewsletterRecipients.Count(x => x.DossierID == newsletterId);
                var newsletterExternalRecipients = ctx.NewsletterExternalRecipients.Count(x => x.DossierId == newsletterId);
                return newsletterRegisteredRecipients + newsletterExternalRecipients;
            }
        }

        /// <summary>
        /// Deletes the news letter by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM NewsletterRecipient WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlNewsletterRecipient = "DELETE FROM NewsletterRecipient where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlNewsletterRecipient, param));
            }
        }

        /// <summary>
        /// Deletes the department by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteDepartmentByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM NewsletterRecipientDept where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByUserId(ICollection<int> userIds)
        {
            const string sqlNewsletterRecipient = "DELETE FROM NewsletterRecipient where DossierID in (select ID from Dossier where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlNewsletterRecipient, param));
            }
        }

        /// <summary>
        /// Deletes the department by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDepartmentByUserId(ICollection<int> userIds)
        {
            const string sqlNewsletterRecipient = "DELETE FROM NewsletterRecipientDept where DossierId in (select ID from Dossier where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlNewsletterRecipient, param));
            }
        }

        /// <summary>
        /// Gets the newsletter recipients details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns the details.
        /// </returns>
        public DataSet GetNewsletterRecipientsDetails(long newsletterId)
        {
            var query = new StringBuilder();
            query.Append("SELECT A.Email FROM NewsletterRecipient INNER JOIN AppUser A ON NewsletterRecipient.UserID = A.UserID ");
            query.Append("AND (A.StartDate IS NULL OR A.StartDate <= dbo.ufn_getDateOnly(GETDATE()) AND A.EndDate IS NULL OR A.EndDate >= dbo.ufn_getDateOnly(GETDATE())) AND A.[Status] NOT IN ('B','D') AND A.MarkDeleted <> 'Y'  ");
            query.Append("INNER JOIN Company C ON C.CompId = A.CompID AND Contract_Start <= dbo.ufn_getDateOnly(GETDATE()) AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(GETDATE())) AND C.MarkDeleted <> 'Y' ");
            query.Append("WHERE NewsletterRecipient.DossierID = @newsletterId ");
            query.Append("UNION ");
            query.Append("SELECT A.Email from NewsletterRecipient ");
            query.Append("INNER JOIN ");
            query.Append("AppUser A On NewsletterRecipient.Userid = A.UserId AND (A.StartDate IS NULL OR A.StartDate <= dbo.ufn_getDateOnly(GETDATE()) AND A.EndDate IS NULL OR A.EndDate >= dbo.ufn_getDateOnly(GETDATE())) AND A.[Status] IN ('D') AND A.MarkDeleted <> 'Y' and NewsletterRecipient.AddedFrom='E' ");
            query.Append("INNER JOIN Company C ON C.CompId = A.CompId AND Contract_Start <= dbo.ufn_getDateOnly(GETDATE()) AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(GETDATE())) AND C.MarkDeleted <> 'Y' ");
            query.Append("WHERE NewsletterRecipient.DossierID = @newsletterId ");
            query.Append("; ");
            query.Append("SELECT Email FROM NewsletterExternalRecipient WHERE DossierId = @newsletterId ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameter("@newsletterId", newsletterId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the newsletter recipient details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter recipient details.
        /// </returns>
        public ICollection<NewsletterRecipientDTO> GetNewsletterRecipientDetails(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsletterRecipients.Join(ctx.AppUsers, recipient => recipient.UserID, user => user.UserID, (recipient, user) => new {NewsletterRecipient = recipient, User = user}).Where(item => item.NewsletterRecipient.DossierID == newsletterId && item.NewsletterRecipient.AddedFrom == DossierSharingAddedFromType.Individual && item.User.MarkDeleted == DeleteStatus.No).OrderBy(item => item.User.FullName).Select(item => new NewsletterRecipientDTO
                {
                    UserID = item.User.UserID,
                    FullName = item.User.FullName,
                    UserStatus = item.User.Status,
                    Email = item.User.Email
                }).ToList();
            }
        }

        /// <summary>
        /// Removes the newsletter recipients data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        public void RemoveNewsletterRecipientsData(long newsletterId)
        {
            using (var ctx =new LegalIntelligenceEntitiesExtended())
            {
                var newsletterRecipients = ctx.NewsletterRecipients.Where(x => x.DossierID == newsletterId && x.AddedFrom != DossierSharingAddedFromType.External).ToList();
                if (newsletterRecipients.HasItem())
                {
                    ctx.NewsletterRecipients.RemoveRange(newsletterRecipients);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the newsletter recipients details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        public void SaveNewsletterRecipientsDetails(ICollection<int> userIds, long newsletterId, string addedFrom)
        {
            if (userIds != null && userIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var userId in userIds)
                    {
                        var recipient = new NewsletterRecipient
                        {
                            UserID = userId,
                            DossierID = newsletterId,
                            AddedFrom = addedFrom
                        };
                        ctx.NewsletterRecipients.Add(recipient);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}