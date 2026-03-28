using LI.Core.Common.Constants;
using LI.Web.Areas.Administrator.Models;
using System.Collections.Generic;

namespace LI.Web.Core.General
{
	/// <summary>
	/// Administrator menu visibility manager class
	/// </summary>
	public static class AdministratorMenuVisibilityManager
	{
		#region Methods

		/// <summary>
		/// Gets the visibility settings.
		/// </summary>
		/// <returns>
		/// Returns Menu visibility
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static MenuVisibility GetVisibilitySettings()
		{
			var isCompanyAdmin = UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator });
			var settings = new MenuVisibility
			{
				ShowCompanies = UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.SsoAdministrator }),
				ShowCompanyUsers = isCompanyAdmin,
				ShowSettings = UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.AcademicEBookshopAdministrator }),
				ShowCompanySettings = isCompanyAdmin,
				ShowNews = isCompanyAdmin,
				ShowContent = UserRoleManagement.IsAccessible(new List<string> { UserRole.InternalContentAdministrator }) && SessionManager.IsAllowInternalContent.HasValue && SessionManager.IsAllowInternalContent.Value,
				ShowDigibiebShop = UserRoleManagement.IsAccessible(new List<string> { UserRole.DigibiebShopAdministrator }),
				ShowPublisherMenu = UserRoleManagement.IsAccessible(new List<string> { UserRole.PublisherShopAdministrator }),
				ShowLibraryCatalog = UserRoleManagement.IsAccessible(new List<string> { UserRole.LibraryCatalogAdministrator }) && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value,
				ShowPublicLibraryCatalog = UserRoleManagement.IsAccessible(new List<string> { UserRole.LibraryCatalogPublicPageAdministrator }) && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value,
				SettingsMenu = new SettingsMenuVisibility(),
				ShowUsers = UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator })
			};
			SetReportsMenuVisibility(settings);
			SetSettingsMenuVisibility(settings);

			return settings;
		}

		/// <summary>
		/// Sets the settings menu visibility.
		/// </summary>
		/// <param name="settings">The settings.</param>
		private static void SetSettingsMenuVisibility(MenuVisibility settings)
		{
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				settings.SettingsMenu.ShowFallbackSetting = true;
			}
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				settings.SettingsMenu.ShowPublisherSso = true;
			}
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				settings.SettingsMenu.ShowWebsiteText = true;
				settings.SettingsMenu.ShowEmailPlaceholder = true;
				settings.SettingsMenu.ShowEmailTemplate = true;
				settings.SettingsMenu.ShowUploadFile = true;
			}
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }))
			{
				settings.SettingsMenu.ShowNewsText = true;
			}
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				settings.SettingsMenu.ShowBatchJobSetting = true;
				settings.SettingsMenu.ShowSourceSubSiteMapping = true;
				settings.SettingsMenu.ShowFeatureText = true;
				settings.SettingsMenu.ShowWebsiteTour = true;
				settings.SettingsMenu.ShowHelpCenter = true;
				settings.SettingsMenu.ShowAcademicBookshopOpenAccessBook = true;
				settings.SettingsMenu.ShowLawConversion = true;
				settings.SettingsMenu.ShowQueryAssistantConfiguration = true;
			}
		}

		/// <summary>
		/// Sets the reports menu visibility.
		/// </summary>
		/// <param name="settings">The settings.</param>
		private static void SetReportsMenuVisibility(MenuVisibility settings)
		{
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				settings.ShowReports = true;
			}
			else if (UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator }))
			{
				settings.ShowReports = true;
			}
			else if (UserRoleManagement.IsAccessible(new List<string> { UserRole.SalesAdministrator }) && !UserRoleManagement.IsAccessible(new List<string> {
				UserRole.InternalContentAdministrator, UserRole.ExternalContentManager, UserRole.DigibiebShopAdministrator, UserRole.LibraryCatalogAdministrator,
				UserRole.PublisherShopAdministrator, UserRole.LibraryCatalogPublicPageAdministrator}))
			{
				settings.ShowSalesReports = true;
			}
			else if (UserRoleManagement.IsAccessible(new List<string> { UserRole.AcademicEBookshopAdministrator }))
			{
				settings.ShowReports = true;
			}
			settings.IsOnlyCompanyAdmin = UserRoleManagement.IsAccessibleOnlyOneRole(UserRole.CompanyAdministrator, false);
		}

		#endregion
	}
}