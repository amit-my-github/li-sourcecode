using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.User
{
	/// <summary>
	/// User preferences repository class
	/// </summary>
	public class UserPreferencesRepository : RepositoryBase, IUserPreferencesRepository
	{
		#region Methods

		/// <summary>
		/// Gets the default user preferences.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference
		/// </returns>
		public UserPreference GetDefaultUserPreferences(int userId)
		{
			Entity.Company companyData;
			string companyDefaultLanguage;
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				companyData = (from company in ctx.Companies
							   join user in ctx.AppUsers on company.CompID equals user.CompID
							   where user.UserID.Equals(userId)
							   select company).FirstOrDefault();
				companyDefaultLanguage = ctx.CompanyLanguageAccesses.Join(ctx.Languages, companyLanguageAccess => companyLanguageAccess.LanguageId, language => language.Id, (companyLanguageAccess, language) => new { CompanyLanguageAccess = companyLanguageAccess, Language = language })
				 .Where(x => x.CompanyLanguageAccess.CompanyId.Equals(companyData.CompID) && x.CompanyLanguageAccess.IsDefault)
				 .Select(item => item.Language.CultureCode).FirstOrDefault();
			}
			var notifyInternalNews = false;
			var defaultLanguage = !string.IsNullOrWhiteSpace(companyDefaultLanguage) ? companyDefaultLanguage : CultureCode.DutchNetherlands;
			if (companyData != null)
			{
				notifyInternalNews = companyData.NotifyInternalNews;
			}
			var defaultUserPreferenceData = new UserPreference
			{
				UserID = userId,
				SendCombineAlertEmail = false,
				IsShowThreeColumnsOnPhp = true,
				IsShowInternalKnowhowWidgetOnPhp = true,
				IsShowSourceWidgetOnPhp = true,
				IsShowAlertWidgetOnPhp = true,
				IsShowDossierWidgetOnPhp = true,
				IsShowLastSearchWidgetOnPhp = true,
				IsShowCustomFilterWidgetOnPhp = true,
				IsShowRssFeedWidgetOnPhp = true,
				IsShowResultNumber = true,
				IsShowCustomLinkWidgetOnPhp = true,
				IsShowPhpSuggestion = true,
				SendInternalNewsEmailForNewsCategory = notifyInternalNews,
				SendInternalNewsEmailForContentCategory = false,
				SendInternalNewsEmailForWebsiteCategory = notifyInternalNews,
				SendInternalNewsEmailForReleaseCategory = false,
				DefaultLanguage = defaultLanguage,
				MultiviewPreference = MultiviewType.Regular,
				IsShowLastVisitedDocumentsOnPhp = true,
				WettenDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence,
				RechtspraakDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence
			};
			return defaultUserPreferenceData;
		}

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		public void SaveSourcePageSortingPreference(int userId, string sortBy)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var result = ctx.UserPreferences.SingleOrDefault(s => s.UserID == userId);
				if (result == null)
				{
					var userPreferenceData = GetDefaultUserPreferences(userId);
					userPreferenceData.SortingBronnen = sortBy;
					ctx.UserPreferences.Add(userPreferenceData);
					ctx.SaveChanges();
				}
				else
				{
					result.SortingBronnen = sortBy;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Saves the dossier page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		public void SaveDossierPageSortingPreference(int userId, string sortBy)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var result = ctx.UserPreferences.SingleOrDefault(s => s.UserID == userId);
				if (result == null)
				{
					var userPreferenceData = GetDefaultUserPreferences(userId);
					userPreferenceData.SortingDossier = sortBy;
					ctx.UserPreferences.Add(userPreferenceData);
					ctx.SaveChanges();
				}
				else
				{
					result.SortingDossier = sortBy;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Saves the alert page sorting preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="sortBy">The sort by.</param>
		public void SaveAlertPageSortingPreference(int userId, string sortBy)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var result = ctx.UserPreferences.SingleOrDefault(s => s.UserID == userId);
				if (result == null)
				{
					var userPreferenceData = GetDefaultUserPreferences(userId);
					userPreferenceData.SortingAlert = sortBy;
					ctx.UserPreferences.Add(userPreferenceData);
					ctx.SaveChanges();
				}
				else
				{
					result.SortingAlert = sortBy;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Saves the user preferences.
		/// </summary>
		/// <param name="userPreference">The user preference.</param>
		public void SaveUserPreferences(UserPreference userPreference)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				ctx.UserPreferences.Add(userPreference);
				ctx.SaveChanges();
			}
		}

		/// <summary>
		/// Gets the show suggestion preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns show suggestion user preference
		/// </returns>
		public bool GetShowSuggestionPreference(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Where(item => item.UserID == userId).Select(item => item.IsShowPhpSuggestion ?? true).FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets the user preference for combined email.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns combined email preference
		/// </returns>
		public bool GetUserPreferenceForCombinedEmail(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.Where(item => item.UserID == userId).Select(item => item.SendCombineAlertEmail).FirstOrDefault();
				return userPreference.HasValue && userPreference.Value;
			}
		}

		/// <summary>
		/// Gets the user preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference
		/// </returns>
		public UserPreference GetUserPreference(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
			}
		}


		/// <summary>
		/// Determines whether three column layout on PHP by user identifier
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns> Return true if three column layout on PHP by user identifier else false.</returns>
		public bool IsThreeColumnLayoutOnPhpByUserId(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Where(item => item.UserID == userId).Select(item => item.IsShowThreeColumnsOnPhp).FirstOrDefault();
			}
		}

		/// <summary>
		/// Updates the specified user preference.
		/// </summary>
		/// <param name="userPreference">The user preference.</param>
		public void Update(UserPreference userPreference)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreferenceData = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userPreference.UserID);
				if (userPreferenceData != null)
				{
					userPreferenceData.SortingPreference = userPreference.SortingPreference;
					userPreferenceData.SendCombineAlertEmail = userPreference.SendCombineAlertEmail;
					userPreferenceData.IsShowPhpSuggestion = userPreference.IsShowPhpSuggestion;
					userPreferenceData.IsShowResultNumber = userPreference.IsShowResultNumber;
					userPreferenceData.IsShowThreeColumnsOnPhp = userPreference.IsShowThreeColumnsOnPhp;
					userPreferenceData.IsShowInternalKnowhowWidgetOnPhp = userPreference.IsShowInternalKnowhowWidgetOnPhp;
					userPreferenceData.IsShowSourceWidgetOnPhp = userPreference.IsShowSourceWidgetOnPhp;
					userPreferenceData.IsShowAlertWidgetOnPhp = userPreference.IsShowAlertWidgetOnPhp;
					userPreferenceData.IsShowDossierWidgetOnPhp = userPreference.IsShowDossierWidgetOnPhp;
					userPreferenceData.IsShowLastSearchWidgetOnPhp = userPreference.IsShowLastSearchWidgetOnPhp;
					userPreferenceData.IsShowCustomFilterWidgetOnPhp = userPreference.IsShowCustomFilterWidgetOnPhp;
					userPreferenceData.IsShowRssFeedWidgetOnPhp = userPreference.IsShowRssFeedWidgetOnPhp;
					userPreferenceData.IsShowCustomLinkWidgetOnPhp = userPreference.IsShowCustomLinkWidgetOnPhp;
					userPreferenceData.SendInternalNewsEmailForNewsCategory = userPreference.SendInternalNewsEmailForNewsCategory;
					userPreferenceData.SendInternalNewsEmailForContentCategory = userPreference.SendInternalNewsEmailForContentCategory;
					userPreferenceData.SendInternalNewsEmailForWebsiteCategory = userPreference.SendInternalNewsEmailForWebsiteCategory;
					userPreferenceData.SendInternalNewsEmailForReleaseCategory = userPreference.SendInternalNewsEmailForReleaseCategory;
					userPreferenceData.DefaultLanguage = userPreference.DefaultLanguage;
					userPreferenceData.IsShowLibraryCatalogWidgetOnPhp = userPreference.IsShowLibraryCatalogWidgetOnPhp;
					userPreferenceData.IsShowLastVisitedDocumentsOnPhp = userPreference.IsShowLastVisitedDocumentsOnPhp;
					userPreferenceData.WettenDocumentOpenPreference = userPreference.WettenDocumentOpenPreference;
					userPreferenceData.RechtspraakDocumentOpenPreference = userPreference.RechtspraakDocumentOpenPreference;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Updates the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void UpdateWebsiteTourPageLastVisitedOn(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.WebsiteTourPageLastVisitedOn = DateTime.Now;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Updates the is show three columns on PHP.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="isShowThreeColumnsOnPhp">if set to <c>true</c> [is show three columns on PHP].</param>
		public void UpdateIsShowThreeColumnsOnPhp(int userId, bool isShowThreeColumnsOnPhp)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.IsShowThreeColumnsOnPhp = isShowThreeColumnsOnPhp;
					ctx.SaveChanges();
				}
			}
		}


		/// <summary>
		/// Saves the multi view option preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="multiviewOptionPreference">The multi view option preference.</param>
		public void SaveMultiviewOptionPreference(int userId, string multiviewOptionPreference)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.MultiviewPreference = multiviewOptionPreference;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the website tour page last visited on.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns website tour page last visited date.
		/// </returns>
		public DateTime? GetWebsiteTourPageLastVisitedOn(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Where(item => item.UserID == userId).Select(item => item.WebsiteTourPageLastVisitedOn).FirstOrDefault();
			}
		}

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyId(ICollection<int> companyIds)
		{
			const string sqlQuery = "DELETE FROM UserPreferences where userID in (select UserID from AppUser where CompID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Deletes the by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByUserId(ICollection<int> userIds)
		{
			const string sqlQuery = "DELETE FROM UserPreferences where userID IN ({0})";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Gets the user language preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns user selected language
		/// </returns>
		public string GetUserLanguagePreference(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Where(x => x.UserID == userId).Select(item => item.DefaultLanguage).FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets the last used sub site.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Site information dto
		/// </returns>
		public SiteInformationDTO GetLastUsedSubSite(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Join(ctx.SiteInformations, u => u.LastVisitedSiteID, s => s.ID, (u, s) => new { u, s }).Where(x => x.u.UserID == userId).Select(x => new SiteInformationDTO { ID = x.s.ID, Code = x.s.Code }).FirstOrDefault();
			}
		}

		/// <summary>
		/// Saves the last visited site identifier preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		public void SaveLastVisitedSiteIdPreference(int userId, int subSiteId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.LastVisitedSiteID = subSiteId;
				}
				else
				{
					var userPreferenceData = GetDefaultUserPreferences(userId);
					userPreferenceData.LastVisitedSiteID = subSiteId;
					ctx.UserPreferences.Add(userPreferenceData);
				}
				ctx.SaveChanges();
			}
		}

		/// <summary>
		/// Updates the default language preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="defaultLanguage">The default language.</param>
		public void UpdateDefaultLanguagePreference(int userId, string defaultLanguage)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.DefaultLanguage = defaultLanguage;
				}
				ctx.SaveChanges();
			}
		}

		/// <summary>
		/// Determines whether NPS is disabled for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// True, if NPS is disabled for the specified user identifier; otherwise false.
		/// </returns>
		public bool IsNpsDisabled(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.UserPreferences.Where(x => x.UserID == userId).Select(item => item.IsNpsDisabled).FirstOrDefault();
			}
		}

		/// <summary>
		/// Updates the is NPS disabled preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="isNpsDisabled">if NPS is disabled then set to true.</param>
		public void UpdateIsNpsDisabledPreference(int userId, bool isNpsDisabled)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var userPreference = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
				if (userPreference != null)
				{
					userPreference.IsNpsDisabled = isNpsDisabled;
				}
				ctx.SaveChanges();
			}
		}

		/// <summary>
		/// Gets the wetten document open preference of user.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns wetten document open preference of user.
		/// </returns>
		public string GetWettenDocumentOpenPreference(int userId)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					return ctx.UserPreferences.Where(x => x.UserID == userId).Select(item => item.WettenDocumentOpenPreference).FirstOrDefault();
				}
			}
			return null;
		}

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void SetWettenDocumentOpenPreference(int userId)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var user = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
					if (user != null)
					{
						user.IsWettenDocumentOpenPreferenceSet = true;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Determines whether is wetten document open preference set for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
		/// </returns>
		public bool IsWettenDocumentOpenPreferenceSet(int userId)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					return ctx.UserPreferences.Where(x => x.UserID == userId).Select(item => item.IsWettenDocumentOpenPreferenceSet).FirstOrDefault();
				}
			}
			return false;
		}

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="newDocumentOpenPreference">The new document open preference.</param>
		public void UpdateWettenDocumentOpenPreference(int userId, string newDocumentOpenPreference)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var user = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
					if (user != null)
					{
						user.WettenDocumentOpenPreference = newDocumentOpenPreference;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Gets the rechtspraak document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns rechtspraak document open preference of user.
		/// </returns>
		public string GetRechtspraakDocumentOpenPreference(int userId)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					return ctx.UserPreferences.Where(x => x.UserID == userId).Select(item => item.RechtspraakDocumentOpenPreference).FirstOrDefault();
				}
			}
			return null;
		}

		/// <summary>
		/// Sets the field for unsubscribing nps email.                                                                      
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void SetNpsEmailUnsubscribed(int userId)
		{
			if (userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var user = ctx.UserPreferences.FirstOrDefault(x => x.UserID == userId);
					if (user != null)
					{
						user.IsNpsEmailUnsubscribed = true;
						ctx.SaveChanges();
					}
				}
			}
		}

		#endregion
	}
}