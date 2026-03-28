using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
	/// <summary>
	/// Interface for the user preferences repository.
	/// </summary>
	public interface IUserPreferencesRepository
	{
		#region Properties

		/// <summary>
		/// Gets or sets the connection string.
		/// </summary>
		/// <value>
		/// The connection string.
		/// </value>
		string ConnectionString { get; set; }

		#endregion

		#region Methods

		/// <summary>
		/// Gets the default user preferences.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference
		/// </returns>
		UserPreference GetDefaultUserPreferences(int userId);

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		void SaveSourcePageSortingPreference(int userId, string sortBy);

		/// <summary>
		/// Saves the user preferences.
		/// </summary>
		/// <param name="userPreference">The user preference.</param>
		void SaveUserPreferences(UserPreference userPreference);

		/// <summary>
		/// Gets the show suggestion preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns show suggestion user preference
		/// </returns>
		bool GetShowSuggestionPreference(int userId);

		/// <summary>
		/// Gets the user preference for combined email.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns combined email preference
		/// </returns>
		bool GetUserPreferenceForCombinedEmail(int userId);

		/// <summary>
		/// Gets the user preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference
		/// </returns>
		UserPreference GetUserPreference(int userId);

		/// <summary>
		/// Determines whether [is three column layout on PHP by user identifier] [the specified user identifier].
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns> Return true if three column layout on PHP by user identifier else false.</returns>
		bool IsThreeColumnLayoutOnPhpByUserId(int userId);

		/// <summary>
		/// Updates the specified user preference.
		/// </summary>
		/// <param name="userPreference">The user preference.</param>
		void Update(UserPreference userPreference);

		/// <summary>
		/// Updates the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		void UpdateWebsiteTourPageLastVisitedOn(int userId);

		/// <summary>
		/// Gets the website tour page last visited on.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Returns website tour page last visited date.</returns>
		DateTime? GetWebsiteTourPageLastVisitedOn(int userId);

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		void DeleteByCompanyId(ICollection<int> companyIds);

		/// <summary>
		/// Deletes the by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		void DeleteByUserId(ICollection<int> userIds);

		/// <summary>
		/// Saves the dossier page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		void SaveDossierPageSortingPreference(int userId, string sortBy);

		/// <summary>
		/// Saves the alert page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		void SaveAlertPageSortingPreference(int userId, string sortBy);

		/// <summary>
		/// Updates the is show three columns on PHP.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="isShowThreeColumnsOnPhp">if set to <c>true</c> then Its three column display on php.</param>
		void UpdateIsShowThreeColumnsOnPhp(int userId, bool isShowThreeColumnsOnPhp);

		/// <summary>
		/// Saves the multi view option preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="multiviewOptionPreference">The multi view option preference.</param>
		void SaveMultiviewOptionPreference(int userId, string multiviewOptionPreference);

		/// <summary>
		/// Gets the user language preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns user selected language
		/// </returns>
		string GetUserLanguagePreference(int userId);

		/// <summary>
		/// Gets the last used sub site.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Site information dto
		/// </returns>
		SiteInformationDTO GetLastUsedSubSite(int userId);

		/// <summary>
		/// Saves the last visited site identifier preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		void SaveLastVisitedSiteIdPreference(int userId, int subSiteId);

		/// <summary>
		/// Updates the default language preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="defaultLanguage">The default language.</param>
		void UpdateDefaultLanguagePreference(int userId, string defaultLanguage);

		/// <summary>
		/// Determines whether NPS is disabled for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// True, if NPS is disabled for the specified user identifier; otherwise false.
		/// </returns>
		bool IsNpsDisabled(int userId);

		/// <summary>
		/// Updates the is NPS disabled preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="isNpsDisabled">if NPS is disabled then set to true.</param>
		void UpdateIsNpsDisabledPreference(int userId, bool isNpsDisabled);

		/// <summary>
		/// Gets the wetten document open preference of user.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns wetten document open preference of user.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		string GetWettenDocumentOpenPreference(int userId);

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		void SetWettenDocumentOpenPreference(int userId);

		/// <summary>
		/// Determines whether is wetten document open preference set for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		bool IsWettenDocumentOpenPreferenceSet(int userId);

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="newDocumentOpenPreference">The new document open preference.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		void UpdateWettenDocumentOpenPreference(int userId, string newDocumentOpenPreference);

		/// <summary>
		/// Gets the rechtspraak document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns rechtspraak document open preference of user.
		/// </returns>
		string GetRechtspraakDocumentOpenPreference(int userId);

		/// <summary>
		/// Sets the field for unsubscribing nps email.  
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		void SetNpsEmailUnsubscribed(int userId);

		#endregion
	}
}