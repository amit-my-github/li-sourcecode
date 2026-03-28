using AutoMapper;
using LI.WebApi.Models.Version1.Search.Navigation;
using LI.WebApi.Models.Version1.Search.Source;
using BusinessModel = LI.Model.BusinessModel.Search;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Sources mapping class
    /// </summary>
    public static class SourcesMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureSourceListRequestModel();
            ConfigureNavigationItemModel();
            ConfigureNavigationGroupModel();
            ConfigureSourceItemModel();
            ConfigureSourceListResponseModel();
            ConfigureSourcePreviewResponseModel();
        }

        /// <summary>
        /// Configures the source list request model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceListRequestModel()
        {
            Mapper.CreateMap<SourceListRequest, BusinessModel.SourceSearch.SourceListRequest>()
                .ForMember(dst => dst.StartOffset, opt => opt.MapFrom(src => src.Start))
                .ForMember(dst => dst.SearchText, opt => opt.MapFrom(src => src.Q))
                .ForMember(dst => dst.SortBy, opt => opt.MapFrom(src => src.Sort))
                .ForMember(dst => dst.NavigationFilters, opt => opt.MapFrom(src => src.Fq))
                .ForMember(dst => dst.UserId, dst => dst.Ignore())
                .ForMember(dst => dst.SearchAction, dst => dst.Ignore())
                .ForMember(dst => dst.SearchTextIndex, dst => dst.Ignore())
                .ForMember(dst => dst.AlphabeticalFilters, opt => opt.Ignore())
                .ForMember(dst => dst.ApplicationName, opt => opt.Ignore())
                .ForMember(dst => dst.AlertId, opt => opt.Ignore())
                .ForMember(dst => dst.ExecutionMode, opt => opt.Ignore())
                .ForMember(dst => dst.InitiatedFrom, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForMember(dst => dst.Days, opt => opt.Ignore())
                .ForMember(dst => dst.PreventLastSearchUpdate, opt => opt.Ignore())
                .ForMember(dst => dst.IncludeCatalog, opt => opt.Ignore())
                .ForMember(dst => dst.IncludeLibraryBook, opt => opt.Ignore())
                .ForMember(dst => dst.IsAdvanceSearchPageCall, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the navigation item model.
        /// </summary>
        private static void ConfigureNavigationItemModel()
        {
            Mapper.CreateMap<BusinessModel.Navigation.NavigationItem, NavigationItem>()
                .ForMember(dst => dst.Text, opt => opt.MapFrom(src => src.DisplayText))
                .ForMember(dst => dst.Filter, opt => opt.MapFrom(src => src.Value))
                .ForSourceMember(src => src.SortingPriority, src => src.Ignore());
        }

        /// <summary>
        /// Configures the navigation group model.
        /// </summary>
        private static void ConfigureNavigationGroupModel()
        {
            Mapper.CreateMap<BusinessModel.Navigation.NavigationGroup, NavigationGroup>()
                  .ForMember(dst => dst.Navigations, opt => opt.MapFrom(src => src.NavigationItems))
                  .ForMember(dst => dst.Text, dst => dst.Ignore())
                  .ForSourceMember(src => src.SortingPriority, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source item model.
        /// </summary>
        private static void ConfigureSourceItemModel()
        {
            Mapper.CreateMap<BusinessModel.SourceSearch.SourceItem, SourceItem>()
                  .ForMember(dst => dst.Publisher, opt => opt.MapFrom(src => src.PublisherName))
                  .ForMember(dst => dst.IssueNumber, opt => opt.MapFrom(src => src.FormattedIssueNumber))
                  .ForMember(dst => dst.PublicationDate, opt => opt.MapFrom(src => src.FormattedPublicationDate))
                  .ForSourceMember(src => src.Id, src => src.Ignore())
                  .ForSourceMember(src => src.PublicationDate, src => src.Ignore())
                  .ForSourceMember(src => src.ShowDocument, src => src.Ignore())
                  .ForSourceMember(src => src.AllowSearch, src => src.Ignore())
                  .ForSourceMember(src => src.SourceType, src => src.Ignore())
                  .ForSourceMember(src => src.IssueYear, src => src.Ignore())
                  .ForSourceMember(src => src.IssueNumber, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source list response model.
        /// </summary>
        private static void ConfigureSourceListResponseModel()
        {
            Mapper.CreateMap<BusinessModel.SourceSearch.SourceListResponse, SourceListResponse>()
                  .ForMember(dst => dst.NavigationGroups, opt => opt.MapFrom(src => src.Navigation))
                  .ForSourceMember(src => src.Status, src => src.Ignore())
                  .ForSourceMember(src => src.Breadcrumb, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source preview response model.
        /// </summary>
        private static void ConfigureSourcePreviewResponseModel()
        {
            Mapper.CreateMap<BusinessModel.SourceSearch.SourcePreviewResponse, SourcePreviewResponse>()
                .ForMember(dst => dst.IssueNumber, opt => opt.MapFrom(src => src.FormattedIssueNumber))
                .ForMember(dst => dst.PublicationDate, opt => opt.MapFrom(src => src.FormattedPublicationDate))
                .ForSourceMember(src => src.Id, src => src.Ignore())
                .ForSourceMember(src => src.ShowAlertLink, src => src.Ignore())
                .ForSourceMember(src => src.ShowAllResultsLink, src => src.Ignore())
                .ForSourceMember(src => src.SourceId, src => src.Ignore());
        }

        #endregion
    }
}