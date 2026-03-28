using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Search result email history repository class
    /// </summary>
    public class SearchResultEmailHistoryRepository: RepositoryBase, ISearchResultEmailHistoryRepository
    {
        #region Methods
        
        /// <summary>
        /// Deletes the search result email histories.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteSearchResultEmailHistories(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userSearchResultEmailHistories = ctx.SearchResultEmailHistories.Where(x => x.UserID == userId);
                if (userSearchResultEmailHistories.Any())
                {
                    foreach (var userSearchResultEmailHistory in userSearchResultEmailHistories)
                    {
                        ctx.SearchResultEmailHistories.Remove(userSearchResultEmailHistory);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email contacts which was used by user recently.</returns>
        public ICollection<string> GetEmailContacts(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SearchResultEmailHistories.Where(e => e.UserID == userId).OrderByDescending(s => s.InsertDate).Select(s => s.Email).ToList();
            }
        }

        /// <summary>
        /// Gets the email contacts history of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns all email contacts history of user.</returns>
        public ICollection<SearchResultEmailHistory> GetEmailHistories(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SearchResultEmailHistories.Where(e => e.UserID == userId).OrderByDescending(s => s.InsertDate).Select(s => s).ToList();
            }
        }

        /// <summary>
        /// Adds the email to dictionary.
        /// </summary>
        /// <param name="emailHistoryContacts">The email history contacts.</param>
        public void Add(ICollection<SearchResultEmailHistory> emailHistoryContacts)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var emailHistoryContact in emailHistoryContacts)
                {
                    ctx.SearchResultEmailHistories.Add(emailHistoryContact);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the specified email history contacts ids.
        /// </summary>
        /// <param name="emailHistoryContactsIds">The email history contacts ids.</param>
        public void Update(ICollection<int> emailHistoryContactsIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.SearchResultEmailHistories.Where(s => emailHistoryContactsIds.Contains(s.ID)).ToList().ForEach(s => s.InsertDate = DateTime.Now);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Removes the specified email history contacts.
        /// </summary>
        /// <param name="emailHistoryContactsIds">The email history contacts ids.</param>
        public void Remove(ICollection<int> emailHistoryContactsIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var emailHistoryContacts = ctx.SearchResultEmailHistories.Where(s => emailHistoryContactsIds.Contains(s.ID)).ToList();
                foreach (var emailHistoryContact in emailHistoryContacts)
                {
                    ctx.SearchResultEmailHistories.Remove(emailHistoryContact);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool DeleteRecentEmailAddress(int userId, string emailAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var emailHistory = ctx.SearchResultEmailHistories.FirstOrDefault(x => x.UserID == userId && x.Email == emailAddress);
                if (emailHistory != null)
                {
                    ctx.SearchResultEmailHistories.Remove(emailHistory);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}
