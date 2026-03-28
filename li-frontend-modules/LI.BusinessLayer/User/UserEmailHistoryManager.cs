using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.User;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User email history manager class
    /// </summary>
    /// <seealso cref="IUserEmailHistoryManager" />
    public class UserEmailHistoryManager : BusinessBase, IUserEmailHistoryManager
    {
        #region Member variables

        /// <summary>
        /// The search result email history repository
        /// </summary>
        private readonly ISearchResultEmailHistoryRepository _searchResultEmailHistoryRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserEmailHistoryManager"/> class.
        /// </summary>
        public UserEmailHistoryManager(string subSiteCode, ISearchResultEmailHistoryRepository searchResultEmailHistoryRepository, IAppUserRepository appUserRepository)
        {
            _searchResultEmailHistoryRepository = searchResultEmailHistoryRepository;
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified email contacts.
        /// </summary>
        /// <param name="emailAddresses">The email addresses.</param>
        /// <param name="userId">The user identifier.</param>
        public void Update(ICollection<string> emailAddresses, int userId)
        {
            if (emailAddresses.HasItem())
            {
                _searchResultEmailHistoryRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                emailAddresses.Remove(_appUserRepository.GetEmailByUserId(userId));
                var currentEmailContacts = _searchResultEmailHistoryRepository.GetEmailHistories(userId);
                var newEmailContacts = new List<string>();
                if (currentEmailContacts.HasItem())
                {
                    var existingEmailContactIds = new List<int>();
                    foreach (var email in emailAddresses)
                    {
                        var currentEmailHistory = currentEmailContacts.FirstOrDefault(s => string.Equals(email, s.Email, StringComparison.OrdinalIgnoreCase));
                        if (currentEmailHistory != null)
                        {
                            existingEmailContactIds.Add(currentEmailHistory.ID);
                        }
                        else
                        {
                            if (!newEmailContacts.Contains(email))
                            {
                                newEmailContacts.Add(email);
                            }
                        }
                    }
                    RemoveEmailContacts(newEmailContacts.Count, currentEmailContacts);
                    UpdateEmailContacts(existingEmailContactIds);
                }
                if (newEmailContacts.HasItem() || !currentEmailContacts.HasItem())
                {
                    var finalNewEmailContacts = newEmailContacts.HasItem() ? newEmailContacts : emailAddresses;
                    AddEmailContacts(userId, finalNewEmailContacts);
                }
            }
        }

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string DeleteRecentEmailAddress(int userId, string emailAddress)
        {
            var status = ResponseStatus.Invalid;
            if (userId > 0 && !string.IsNullOrWhiteSpace(emailAddress))
            {
                status = _searchResultEmailHistoryRepository.DeleteRecentEmailAddress(userId, emailAddress) ? ResponseStatus.Success : ResponseStatus.Invalid;
            }
            return status;
        }

        /// <summary>
        /// Adds the email contacts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddresses">The email addresses.</param>
        private void AddEmailContacts(int userId, ICollection<string> emailAddresses)
        {
            if (emailAddresses.HasItem())
            {
                var newEmailAddresses = new List<SearchResultEmailHistory>();
                for (var i = 0; i < Math.Min(ConfigurationParameter.MaxEmailAddressToStoreForSearchResult, emailAddresses.Count); i++)
                {
                    var emailAddress = emailAddresses.ElementAt(i);
                    if (!string.IsNullOrWhiteSpace(emailAddress))
                    {
                        newEmailAddresses.Add(new SearchResultEmailHistory
                        {
                            Email = emailAddress,
                            InsertDate = DateTime.Now,
                            UserID = userId
                        });
                    }
                }
                if (newEmailAddresses.HasItem())
                {
                    _searchResultEmailHistoryRepository.Add(newEmailAddresses);
                }
            }
        }

        /// <summary>
        /// Updates the email contacts.
        /// </summary>
        /// <param name="existingEmailContactIds">The existing email contact ids.</param>
        private void UpdateEmailContacts(ICollection<int> existingEmailContactIds)
        {
            if (existingEmailContactIds.HasItem())
            {
                _searchResultEmailHistoryRepository.Update(existingEmailContactIds);
            }
        }

        /// <summary>
        /// Removes the email contacts.
        /// </summary>
        /// <param name="newEmailContactsCount">The new email contacts count.</param>
        /// <param name="currentEmailContacts">The current email contacts.</param>
        private void RemoveEmailContacts(int newEmailContactsCount, ICollection<SearchResultEmailHistory> currentEmailContacts)
        {
            var totalEmailContacts = currentEmailContacts.Count + newEmailContactsCount;
            if (totalEmailContacts > ConfigurationParameter.MaxEmailAddressToStoreForSearchResult)
            {
                var removeEmailContact = new List<int>();
                var position = currentEmailContacts.Count - 1;
                do
                {
                    removeEmailContact.Add(currentEmailContacts.ElementAt(position).ID);
                    totalEmailContacts--;
                    position--;
                } while (totalEmailContacts > ConfigurationParameter.MaxEmailAddressToStoreForSearchResult && position >= 0);

                if (removeEmailContact.HasItem())
                {
                    _searchResultEmailHistoryRepository.Remove(removeEmailContact);
                }
            }
        }

        #endregion
    }
}
