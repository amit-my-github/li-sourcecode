using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert search information parser class
    /// </summary>
    public class AlertSearchInformationParser : BusinessBase, IAlertSearchInformationParser
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The alert search information
        /// </summary>
        private IDictionary<string, ICollection<string>> _alertSearchInformation;

        /// <summary>
        /// The image tag regex
        /// </summary>
        private const string ImageTagRegex = "<img[^>]+\\>";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSearchInformationParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The subsite code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public AlertSearchInformationParser(string subSiteCode, IDossierRepository dossierRepository, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _dossierRepository = dossierRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified alert search information.
        /// </summary>
        /// <param name="alertSearchInformation">The alert search information.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns search information related to alert
        /// </returns>
        public IDictionary<string, ICollection<string>> Parse(string alertSearchInformation, string searchType)
        {
            _alertSearchInformation = new Dictionary<string, ICollection<string>>();
            var searchInformation = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alertSearchInformation));
            if (!string.IsNullOrWhiteSpace(searchType) && searchInformation != null)
            {
                switch (searchType)
                {
                    case SearchType.Comprehensive:
                        ParseComprehensiveSearchAlertDetails(searchInformation);
                        break;
                    case SearchType.CurrentContent:
                        ParseCurrentContentSearchAlertDetails(searchInformation);
                        break;
                    case SearchType.DocumentBrowserWithBron:
                        ParseDocumentBrowserWithBronAlertDetails(searchInformation);
                        break;
                    case SearchType.Basic:
                        ParseBasicSearchAlertDetails(searchInformation);
                        break;
                    case SearchType.Dossier:
                        ParseDossierAlertDetails(searchInformation);
                        break;
                    case SearchType.ParliamentHistory:
                        ParseParliamentHistoryAlertDetails(searchInformation);
                        break;
                }
                if (!string.IsNullOrWhiteSpace(searchInformation.Breadcrumb))
                {
                    _alertSearchInformation.Add(AlertSearchInformation.Filters, new List<string> { Regex.Replace(searchInformation.Breadcrumb, ImageTagRegex, "-", RegexOptions.None, TimeSpan.FromSeconds(60)) });
                }
            }
            return _alertSearchInformation;
        }

        /// <summary>
        /// Parse alert details for comprehensive search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseComprehensiveSearchAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (!string.IsNullOrWhiteSpace(searchInformation.SearchText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.SearchFor, new List<string> { searchInformation.SearchText });
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.DateFilterOption) || !string.IsNullOrWhiteSpace(searchInformation.FromDate) || !string.IsNullOrWhiteSpace(searchInformation.IsBooleanWildcard) || searchInformation.IsExtended || !string.IsNullOrWhiteSpace(searchInformation.ComprehensiveSearchBreadcrumb))
            {
                _alertSearchInformation.Add(AlertSearchInformation.Criteria, new List<string> { TextResourceManager.GetResource(TextResourceKeys.AdvanceSearchCriteriaMessage, UiCultureCode) });
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.TitleText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.SearchInTitles, new List<string> { searchInformation.TitleText });
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.NotText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.WithoutWords, new List<string> { searchInformation.NotText });
            }
            if (!string.IsNullOrWhiteSpace(searchInformation.AuthorText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.Author, new List<string> { searchInformation.AuthorText });
            }
        }

        /// <summary>
        /// Parse alert details for current content search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseCurrentContentSearchAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (!string.IsNullOrWhiteSpace(searchInformation.PublicationId))
            {
                var selectedTitles = new List<string>();
                var publicationTitleIds = searchInformation.PublicationId.Split(",".ToCharArray()).Select(x => Convert.ToInt32(x, CultureInfo.InvariantCulture)).ToList();
                _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var publicationTitles = _publicationTitlesRepository.GetPublicationNames(publicationTitleIds);
                if (publicationTitles.HasItem())
                {
                    selectedTitles.AddRange(publicationTitles);
                }
                if (selectedTitles.HasItem())
                {
                    _alertSearchInformation.Add(AlertSearchInformation.Sources, selectedTitles);
                }
            }
        }

        /// <summary>
        /// Parse alert details for basic search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseBasicSearchAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (!string.IsNullOrWhiteSpace(searchInformation.SearchText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.SearchFor, new List<string> { searchInformation.SearchText });
            }
        }

        /// <summary>
        /// Parse alert details for dossier search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseDossierAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (searchInformation.DossierId > 0)
            {
                var dossierName = _dossierRepository.GetDossierName(searchInformation.DossierId);
                if (!string.IsNullOrWhiteSpace(dossierName))
                {
                    _alertSearchInformation.Add(AlertSearchInformation.Dossier, new List<string> { dossierName });
                }
            }
        }

        /// <summary>
        /// Parse alert details for parliament history search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseParliamentHistoryAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (!string.IsNullOrWhiteSpace(searchInformation.ParliamentHistoryText))
            {
                _alertSearchInformation.Add(AlertSearchInformation.SearchFor, new List<string> { searchInformation.ParliamentHistoryText });
            }
        }

        /// <summary>
        /// Parse alert details for source search.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        private void ParseDocumentBrowserWithBronAlertDetails(Model.BusinessModel.Awareness.AlertSearchInformation searchInformation)
        {
            if (!string.IsNullOrWhiteSpace(searchInformation.Sources) && !string.IsNullOrWhiteSpace(searchInformation.SourceSelectedNodes))
            {
                var selectedTitles = new List<string>();
                if (searchInformation.SourceSelectedNodes.Contains("|"))
                {
                    searchInformation.SourceSelectedNodes = GetCommaSeperatedTitleNodes(searchInformation.SourceSelectedNodes);
                }
                var publicationTitleIds = searchInformation.SourceSelectedNodes.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(item => !string.IsNullOrWhiteSpace(item)).Select(x => Convert.ToInt32(x, CultureInfo.InvariantCulture)).ToList();
                _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var publicationTitles = _publicationTitlesRepository.GetPublicationNames(publicationTitleIds);
                if (publicationTitles != null && publicationTitles.Count > 0)
                {
                    selectedTitles.AddRange(publicationTitles);
                }
                if (selectedTitles.HasItem())
                {
                    _alertSearchInformation.Add(AlertSearchInformation.Sources, selectedTitles);
                }
            }
        }

        /// <summary>
        /// Gets the comma seperated title nodes.
        /// </summary>
        /// <param name="selectedTitleNodes">The selected title nodes.</param>
        /// <returns>
        /// Returns string of comma seperated title nodes ids.
        /// </returns>
        private static string GetCommaSeperatedTitleNodes(string selectedTitleNodes)
        {
            var titleIds = new System.Text.StringBuilder();
            foreach (var titleNode in selectedTitleNodes.Trim().Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries))
            {
                var node = titleNode.Trim().Split("|".ToCharArray());
                if (node.Length > 1)
                {
                    var titleId = string.Empty;
                    if (node[1].Trim().Contains("_"))
                    {
                        var internalNode = node[1].Trim().Split("_".ToCharArray());
                        if (internalNode.Length > 1)
                        {
                            titleId = node[1].Trim().Split("_".ToCharArray())[1];
                        }
                    }
                    else
                    {
                        titleId = node[1].Trim();
                    }
                    titleIds.Append(titleId + ",");
                }
                else if (node.Length == 1)
                {
                    titleIds.Append(node[0].Trim() + ",");
                }
            }
            return titleIds.ToString().Trim(",".ToCharArray());
        }

        #endregion
    }
}