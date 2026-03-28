using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Resources.Localization;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature link generator
    /// </summary>
    public static class SpecialFeatureLinkGenerator
    {
        #region Methods

        /// <summary>
        /// Gets the specified special feature link.
        /// </summary>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <param name="documentLinkDisplayType">Display type of the document link.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns special feature link by name.
        /// </returns>
        public static SpecialFeatureLink Get(string specialFeatureName, string documentLinkDisplayType, string uiCultureCode)
        {
            SpecialFeatureLink specialFeatureLink = null;
            if (!string.IsNullOrWhiteSpace(specialFeatureName))
            {
                specialFeatureLink = GetSpecialFeatureByDisplayType(documentLinkDisplayType, uiCultureCode)?.FirstOrDefault(x => x.Name.Equals(specialFeatureName));
            }
            return specialFeatureLink;
        }

        /// <summary>
        /// Gets the filter query.
        /// </summary>
        /// <param name="specialFeatures">The special features.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns filter query from special feature value.
        /// </returns>
        public static string GetFilterQuery(ICollection<string> specialFeatures, string specialFeatureName)
        {
            var specialFeatureValue = GetValue(specialFeatures, specialFeatureName);
            return specialFeatureValue != null && specialFeatureValue.StartsWith("fq=", StringComparison.OrdinalIgnoreCase) ? specialFeatureValue.Substring(3).ToUrlDecode() : null;
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="specialFeatures">The special features.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns special feature value.
        /// </returns>
        public static string GetValue(ICollection<string> specialFeatures, string specialFeatureName)
        {
            return specialFeatures.HasItem() && !string.IsNullOrWhiteSpace(specialFeatureName) ? specialFeatures.Where(x => !string.IsNullOrWhiteSpace(x) && x.IndexOf('|') > -1 && string.Equals(x.Substring(0, x.IndexOf('|')).Trim(), specialFeatureName, StringComparison.OrdinalIgnoreCase)).Select(x => x.Substring(x.IndexOf('|') + 1)).FirstOrDefault() : null;
        }

        /// <summary>
        /// Generates special feature links for the specified solr document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="documentLinkDisplayType">Display type of the document link.</param>
        /// <param name="action">The action.</param>
        /// <param name="withFilterQuery">if set to <c>true</c> with filter query.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns a list of special feature links for specified solr document.
        /// </returns>
        public static ICollection<SpecialFeatureLink> Generate(SolrDocument solrDocument, string documentLinkDisplayType, string action, bool withFilterQuery, string uiCultureCode)
        {
            ICollection<SpecialFeatureLink> specialFeatureLinks = null;
            if (solrDocument != null)
            {
                var documentSpecialFeatures = solrDocument.GetValue<string[]>(SearchIndex.SpecialFeatures);
                if (documentSpecialFeatures.HasItem())
                {
                    var specialFeaturesByDisplayType = GetSpecialFeatureByDisplayType(documentLinkDisplayType, uiCultureCode);
                    RefineSpecialFeaturesByAction(specialFeaturesByDisplayType, action);
                    specialFeatureLinks = new List<SpecialFeatureLink>();
                    foreach (var feature in documentSpecialFeatures)
                    {
                        if (!string.IsNullOrWhiteSpace(feature) && feature.IndexOf('|') > -1)
                        {
                            var specialFeatureKey = feature.Substring(0, feature.IndexOf('|')).Trim();
                            var specialFeatureValue = new string(feature.Skip(feature.IndexOf('|') + 1).Take(feature.Length).ToArray()).Trim();
                            var specialFeature = specialFeaturesByDisplayType.FirstOrDefault(x => string.Equals(specialFeatureKey, x.Name, StringComparison.OrdinalIgnoreCase));
                            if (specialFeature != null && !string.IsNullOrWhiteSpace(specialFeatureValue))
                            {
                                SetSpecialFeature(specialFeatureValue, withFilterQuery, solrDocument, specialFeature);
                                specialFeatureLinks.Add(specialFeature);
                            }
                        }
                    }
                    if (specialFeatureLinks.HasItem())
                    {
                        SetOverviewSpecialFeature(specialFeatureLinks, specialFeaturesByDisplayType);
                    }
                }
            }
            return specialFeatureLinks?.OrderBy(x => x.SortingPriority).ToList();
        }

        /// <summary>
        /// Gets the searchable special features.
        /// </summary>
        /// <returns>Searchable special features name</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<string> GetSearchableSpecialFeaturesName()
        {
            var searchableSpecialFeatures = new List<string>();
            var specialFeatures = GetSpecialFeatureLinks(CultureCode.DutchNetherlands);
            searchableSpecialFeatures.AddRange(specialFeatures.Where(x => string.Equals(x.Action, SpecialFeatureLinkAction.Search, StringComparison.OrdinalIgnoreCase)).Select(x => x.Name));
            return searchableSpecialFeatures;
        }

        /// <summary>
        /// Refines the special features by action.
        /// </summary>
        /// <param name="specialFeatures">The special features.</param>
        /// <param name="action">The special feature link action.</param>
        private static void RefineSpecialFeaturesByAction(ICollection<SpecialFeatureLink> specialFeatures, string action)
        {
            if (!string.IsNullOrWhiteSpace(action))
            {
                var filteredSpecialFeatures = specialFeatures.Where(x => string.Equals(x.Action, action, StringComparison.OrdinalIgnoreCase)).ToList();
                specialFeatures.Clear();
                if (filteredSpecialFeatures.Any())
                {
                    specialFeatures.AddRange(filteredSpecialFeatures);
                }
            }
        }

        /// <summary>
        /// Gets the specified document link display type.
        /// </summary>
        /// <param name="documentLinkDisplayType">Display type of the document link.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns special features based on the display type.
        /// </returns>
        private static ICollection<SpecialFeatureLink> GetSpecialFeatureByDisplayType(string documentLinkDisplayType, string uiCultureCode)
        {
            var links = GetSpecialFeatureLinks(uiCultureCode);
            ICollection<SpecialFeatureLink> specialFeatureLinks = new List<SpecialFeatureLink>();
            if (string.Equals(documentLinkDisplayType, DocumentLinkDisplayType.Result, StringComparison.OrdinalIgnoreCase))
            {
                var excludeForResultSpecialFeature = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawPolicy };
                specialFeatureLinks.AddRange(links.Where(x => x.DisplayInSearchResult && !excludeForResultSpecialFeature.Contains(x.Name)).ToList());
            }
            else if (string.Equals(documentLinkDisplayType, DocumentLinkDisplayType.Preview, StringComparison.OrdinalIgnoreCase))
            {
                specialFeatureLinks.AddRange(links.Where(x => x.DisplayInPreview).ToList());
            }
            else if (string.Equals(documentLinkDisplayType, DocumentLinkDisplayType.Filter, StringComparison.OrdinalIgnoreCase))
            {
                specialFeatureLinks.AddRange(links.Where(x => x.DisplayInFilterPanel).ToList());
            }
            else
            {
                specialFeatureLinks.AddRange(links.ToList());
            }
            return specialFeatureLinks;
        }

        /// <summary>
        /// Sets the special feature action.
        /// </summary>
        /// <param name="specialFeatureValue">The special feature value.</param>
        /// <param name="withFilterQuery">if set to <c>true</c> [with filter query].</param>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="specialFeature">The special feature.</param>
        private static void SetSpecialFeature(string specialFeatureValue, bool withFilterQuery, SolrDocument solrDocument, SpecialFeatureLink specialFeature)
        {
            if (specialFeatureValue.StartsWith("link=", StringComparison.OrdinalIgnoreCase) || specialFeatureValue.StartsWith("url=", StringComparison.OrdinalIgnoreCase))
            {
                specialFeature.Action = SpecialFeatureLinkAction.DirectLink;
            }
            else if (specialFeatureValue.StartsWith("fq=", StringComparison.OrdinalIgnoreCase))
            {
                specialFeature.Action = SpecialFeatureLinkAction.Search;
                specialFeature.FilterQuery = withFilterQuery ? specialFeatureValue.Substring(3).ToUrlDecode() : null;
            }
            else if (!string.Equals(specialFeature.Name, SpecialFeatureLinkType.LawConversionTable, StringComparison.OrdinalIgnoreCase))
            {
                specialFeature.Action = SpecialFeatureLinkAction.Dependency;
                SetSpecialFeatureDependencies(solrDocument, specialFeature, specialFeatureValue);
            }
        }

        /// <summary>
        /// Sets the special feature dependencies.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="specialFeature">The special feature.</param>
        /// <param name="specialFeatureValue">The special feature value.</param>
        private static void SetSpecialFeatureDependencies(SolrDocument solrDocument, SpecialFeatureLink specialFeature, string specialFeatureValue)
        {
            var solrDocumentField = solrDocument?.Fields?.FirstOrDefault(field => string.Equals(specialFeatureValue, field.Name, StringComparison.OrdinalIgnoreCase));
            if (solrDocumentField != null)
            {
                specialFeature.KeyParameter = solrDocumentField.Name;
                if (solrDocumentField.IsMultivalued && solrDocumentField.FieldType == typeof(string[]))
                {
                    specialFeature.KeyParameterValues.AddRange((string[])solrDocumentField.Value);
                }
                else if (!solrDocumentField.IsMultivalued && (solrDocumentField.FieldType == typeof(string) || solrDocumentField.FieldType == typeof(bool?) || solrDocumentField.FieldType == typeof(int?)))
                {
                    specialFeature.KeyParameterValues.Add(Convert.ToString(solrDocumentField.Value, CultureInfo.InvariantCulture)?.Trim());
                }
            }
        }

        /// <summary>
        /// Gets the special feature links.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns special feature link objects
        /// </returns>
        private static IEnumerable<SpecialFeatureLink> GetSpecialFeatureLinks(string uiCultureCode)
        {
            return new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink {SortingPriority = 1, Name = SpecialFeatureLinkType.LawHistory, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawHistory, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawHistory, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawHistory, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 2, Name = SpecialFeatureLinkType.LawComment, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawComment, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawComment, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawComment, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 3, Name = SpecialFeatureLinkType.LawBase, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawBase, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawBase, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search},
                new SpecialFeatureLink {SortingPriority = 4, Name = SpecialFeatureLinkType.NederlandVersionLink, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureNederlandVersionLink, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureNederlandVersionLink, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = false, DisplayInPreview = false, Action = SpecialFeatureLinkAction.VersionLink},
                new SpecialFeatureLink {SortingPriority = 5, Name = SpecialFeatureLinkType.What, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureWhat, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureWhat, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = false, DisplayInPreview = false, Action = SpecialFeatureLinkAction.ParliamentHistory, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipWhat, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 6, Name = SpecialFeatureLinkType.LawDelegated, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawDelegated, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawDelegated, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = true, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawDelegated, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 7, Name = SpecialFeatureLinkType.LawPolicy, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawPolicy, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawPolicy, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = true, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawPolicy, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 8, Name = SpecialFeatureLinkType.LawReference, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawReference, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawReference, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = true, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawReference, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 9, Name = SpecialFeatureLinkType.OfficialPublicationDossier, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialPublicationDossierInResult, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialPublicationDossierInFilter, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipOfficialPublicationDossierInResult, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 10, Name = SpecialFeatureLinkType.OfficialPublication, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialPublication, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialPublication, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipOfficialPublication, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 11, Name = SpecialFeatureLinkType.OfficialJournal, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialJournal, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialJournal, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipOfficialJournal, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 12, Name = SpecialFeatureLinkType.OfficialAgenda, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialAgenda, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureOfficialAgenda, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipOfficialAgenda, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 13, Name = SpecialFeatureLinkType.LawNavigator, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawNavigator, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawNavigator, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.DirectLink, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawNavigator, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 14, Name = SpecialFeatureLinkType.LawRelation, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawRelation, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawRelation, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = true, Action = SpecialFeatureLinkAction.Search},
                new SpecialFeatureLink {SortingPriority = 15, Name = SpecialFeatureLinkType.Mentions, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureMentions, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureMentions, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipMentions, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 16, Name = SpecialFeatureLinkType.Ecli, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureEuropeanCaseLawIdentifier, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureEuropeanCaseLawIdentifier, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.Search, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipEcli, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 17, Name = SpecialFeatureLinkType.ParliamentaryDossier, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureParliamentaryDossier, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureParliamentaryDossier, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = true, Action = SpecialFeatureLinkAction.Search},
                new SpecialFeatureLink {SortingPriority = 18, Name = SpecialFeatureLinkType.Treaty, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTreaty, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTreaty, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.DirectLink, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipTreaty, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 19, Name = SpecialFeatureLinkType.SourceExtern, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureSourceExtern, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureSourceExtern, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = true, DisplayInPreview = false, Action = SpecialFeatureLinkAction.DirectLink, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipSourceExtern, uiCultureCode)},
                new SpecialFeatureLink {SortingPriority = 20, Name = SpecialFeatureLinkType.LawConversionTable, LabelOnSearchResultPage = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawConversionTable, uiCultureCode), LabelOnFilterPanel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawConversionTable, uiCultureCode), DisplayInSearchResult = true, DisplayInFilterPanel = false, DisplayInPreview = false, Action = SpecialFeatureLinkAction.LawConversionTable, Tooltip = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawConversionTable, uiCultureCode)}
            };
        }

        /// <summary>
        /// Sets the overview special feature.
        /// </summary>
        /// <param name="specialFeatureLinks">The special feature links.</param>
        /// <param name="specialFeaturesByDisplayType">Display type of the special features by.</param>
        private static void SetOverviewSpecialFeature(ICollection<SpecialFeatureLink> specialFeatureLinks, ICollection<SpecialFeatureLink> specialFeaturesByDisplayType)
        {
            if (specialFeatureLinks.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.LawHistory, StringComparison.OrdinalIgnoreCase)) && specialFeaturesByDisplayType.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.What, StringComparison.OrdinalIgnoreCase)))
            {
                specialFeatureLinks.Add(specialFeaturesByDisplayType.FirstOrDefault(x => string.Equals(x.Name, SpecialFeatureLinkType.What, StringComparison.OrdinalIgnoreCase)));
            }
        }

        #endregion
    }
}
