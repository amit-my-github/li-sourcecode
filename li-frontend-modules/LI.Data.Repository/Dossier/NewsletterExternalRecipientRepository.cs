using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    ///  Newsletter external recipient repository class.
    /// </summary>
    public class NewsletterExternalRecipientRepository : RepositoryBase, INewsletterExternalRecipientRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        public void DeleteExternalRecipients(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var deleteRecipients = ctx.NewsletterExternalRecipients.Where(item => item.DossierId == newsletterId);
                foreach (var deleteRecipient in deleteRecipients)
                {
                    ctx.NewsletterExternalRecipients.Remove(deleteRecipient);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the external recipient by email.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="externalRecipientEmails">The external recipient emails.</param>
        public void DeleteExternalRecipientByEmail(long newsletterId, ICollection<string> externalRecipientEmails)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var deleteRecipients = ctx.NewsletterExternalRecipients.Where(item => item.DossierId == newsletterId && externalRecipientEmails.Contains(item.Email));
                foreach (var deleteRecipient in deleteRecipients)
                {
                    ctx.NewsletterExternalRecipients.Remove(deleteRecipient);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Saves the external recipient.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="email">The email.</param>
        public void SaveExternalRecipient(long newsletterId, string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recipient = new NewsletterExternalRecipient
                {
                    DossierId = newsletterId,
                    Email = email
                };
                ctx.NewsletterExternalRecipients.Add(recipient);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns all the external recipients of given newsletter id.
        /// </returns>
        public ICollection<string> GetExternalRecipients(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsletterExternalRecipients.Where(x => x.DossierId == newsletterId).Select(x => x.Email).ToList();
            }
        }

        /// <summary>
        /// Determines whether is recipient exist to the specified newsletter identifier.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// True, if recipient exist to the specified newsletter identifier; otherwise, false.
        /// </returns>
        public bool IsRecipientExist(long newsletterId, string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsletterExternalRecipients.Count(x => x.DossierId == newsletterId && x.Email == email) > 0;
            }
        }

        /// <summary>
        /// Delete the by user cleanup.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM NewsletterExternalRecipient where DossierId in(select Id from Dossier where UserId IN ({0}))";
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
            const string sqlNewsletterRecipient = "DELETE FROM NewsletterExternalRecipient where DossierId in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlNewsletterRecipient, param));
            }
        }

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByUserId(ICollection<int> userIds)
        {
            const string sqlNewsletterRecipient = "DELETE FROM NewsletterExternalRecipient where DossierId in (select ID from Dossier where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlNewsletterRecipient, param));
            }
        }

        #endregion
    }
}