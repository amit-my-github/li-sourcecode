using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Query;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search.Navigation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Dossier tag navigation provider class.
    /// </summary>
    public class DossierTagNavigationProvider : BusinessBase, IDossierTagNavigationProvider
    {
        #region Member variables

        /// <summary>
        /// The dosssier document tag repository
        /// </summary>
        private readonly IDossierDocTagRepository _dossierDocTagRepository;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierTagNavigationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierDocTagRepository">The dosssier document tag repository.</param>
        public DossierTagNavigationProvider(string subSiteCode, IDossierDocTagRepository dossierDocTagRepository)
        {
            _dossierDocTagRepository = dossierDocTagRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the tag navigations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="clickedTagIds">The clicked tag ids.</param>
        /// <returns>
        /// Returns tag navigations.
        /// </returns>
        public NavigationGroup GetTagNavigations(DossierTagNavigationRequest request, ICollection<long> clickedTagIds)
        {
            if (request != null && request.Documents != null && request.Documents.Count > 0 && request.DossierId > 0)
            {
                var isTextSearch = !string.IsNullOrWhiteSpace(request.SearchText);
                var clickedTags = new List<long>();
                if (clickedTagIds.HasItem())
                {
                    clickedTags.AddRange(clickedTagIds);
                }
                var selectedTagNavigations = ParseTagsSelectionFilter(request.Filters);    
                if (selectedTagNavigations != null)
                {
                    clickedTags.AddRange(selectedTagNavigations.ExcludedTags);
                    foreach (var tag in selectedTagNavigations.IncludedTags)
                    {
                        clickedTags.AddRange(tag);
                    }
                }
                _dossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var navigationTags = _dossierDocTagRepository.GetDocumentTags(request.DossierId, clickedTags, request.Documents, request.PendingNotes, isTextSearch);
                if (navigationTags != null && navigationTags.Tables[0].Rows.Count > 0)
                {
                    var navigationItems = new List<NavigationItem>();
                    var navigationGroup = new NavigationGroup
                    {
                        DisplayText = CustomNavigations.DossierTags,
                        SortingPriority = -20,
                        Field = CustomNavigations.DossierTags
                    };
                    var navigationItem = navigationTags.Tables[0].AsEnumerable().Select(navigationTag => new NavigationItem
                    {
                        DisplayText = navigationTag.Field<string>("TagName"),
                        Value = Convert.ToString(navigationTag.Field<long>("ID"), CultureInfo.InvariantCulture),
                        Count = navigationTag.Field<int>("TagCounts"),
                        SortingPriority = 0
                    }).ToList();
                    navigationItems.AddRange(navigationItem);
                    navigationGroup.NavigationItems = new List<NavigationItem>();
                    navigationGroup.NavigationItems.AddRange(navigationItems);
                    return navigationGroup;
                }
            }
            return null;
        }

        /// <summary>
        /// Parses the tags selection filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <returns>Returns dossier tags selected.</returns>
        public TagSelection ParseTagsSelectionFilter(ICollection<string> filters)
        {
            var tagSelection = new TagSelection();
            if (filters != null && filters.Count > 0)
            {
                var formattedFilters = filters.Select(filter => SolrQueryComment.HasComment(filter) ? SolrQueryComment.Extract(filter).Query : filter).ToList();
                var dossierTags = formattedFilters.Where(item => item.Contains(CustomNavigations.DossierTags + ":"));
                foreach (var dossierTag in dossierTags)
                {
                    var isNegativeFilter = NavigationUtility.IsNegativeFilter(dossierTag);
                    if (!string.IsNullOrWhiteSpace(dossierTag))
                    {
                        var documentTags = NavigationUtility.ParseFilter(dossierTag);
                        if (documentTags.Item2 != null && documentTags.Item2.Count > 0)
                        {
                            if (isNegativeFilter)
                            {
                                foreach (var tag in documentTags.Item2)
                                {
                                    AddAndRemoveDuplicateTags(tagSelection.ExcludedTags, Convert.ToInt64(tag, CultureInfo.InvariantCulture));
                                }
                            }
                            else
                            {
                                if (documentTags.Item2.HasItem())
                                {
                                    var tagIdlist = new List<long>();
                                    if (documentTags.Item2.Count > 1)
                                    {                                        
                                        foreach (var tag in documentTags.Item2)
                                        {
                                            tagIdlist.Add(Convert.ToInt64(tag, CultureInfo.InvariantCulture));
                                        }                                        
                                    }
                                    else
                                    {
                                        tagIdlist.Add(Convert.ToInt64(documentTags.Item2.First(), CultureInfo.InvariantCulture));
                                    }
                                    tagSelection.IncludedTags.Add(tagIdlist);
                                }
                            }
                        }
                    }
                }
            }
            return tagSelection;
        }

        /// <summary>
        /// Adds the and remove duplicate tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="appliedTag">The applied tag.</param>
        private static void AddAndRemoveDuplicateTags(ICollection<long> tags, long appliedTag)
        {
            if (!tags.Contains(appliedTag))
            {
                tags.Add(appliedTag);
            }
        }

        #endregion

    }
}