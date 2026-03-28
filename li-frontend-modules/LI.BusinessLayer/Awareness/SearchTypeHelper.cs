using LI.Core.Common.Constants;
using LI.Resources.Localization;

namespace LI.BusinessLayer.Awareness
{
	/// <summary>
	/// Search type helper
	/// </summary>
	public static class SearchTypeHelper
	{

		#region Methods

		/// <summary>
		/// Gets the type of the search.
		/// </summary>
		/// <param name="searchType">Type of the search.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		/// <returns>
		/// Search type
		/// </returns>
		public static string GetSearchType(string searchType, string uiCultureCode)
		{
			var searchTypeText = string.Empty;
			if (!string.IsNullOrWhiteSpace(searchType))
			{
				switch (searchType)
				{
					case SearchType.Comprehensive:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.SearchTypeComprehensiveSearch, uiCultureCode);
						break;
					case SearchType.CurrentContent:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.RecentlyAppeared, uiCultureCode);
						break;
					case SearchType.Basic:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.SearchTypeBasicSearch, uiCultureCode);
						break;
					case SearchType.Dossier:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.Dossier, uiCultureCode);
						break;
					case SearchType.ParliamentHistory:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.References, uiCultureCode);
						break;
					case SearchType.DocumentBrowserWithBron:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.SearchTypeDocumentBrowserWithBron, uiCultureCode);
						break;
					case SearchType.SourceAndCatalog:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.SearchTypeSourceAndCatalog, uiCultureCode);
						break;
					case SearchType.Library:
						searchTypeText = TextResourceManager.GetResource(TextResourceKeys.SearchTypeLibrary, uiCultureCode);
						break;
				}
			}
			return searchTypeText;
		}

		#endregion

	}
}
