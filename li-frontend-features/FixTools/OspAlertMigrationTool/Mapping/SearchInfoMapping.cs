using AutoMapper;
using System.Linq;
using System.Xml.Linq;

namespace OspAlertMigrationTool.Mapping
{
    /// <summary>
    /// Search information mapping class
    /// </summary>
    public static class SearchInfoMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            MappingBasicSearchInfo();
            MappingSourceSearchInfo();
            MappingDossierSearchInfo();
            MappingParliamentHistorySearchInfo();
            MappingComprehensiveSearchInfo();
            MappingComprehensiveOthersSearchInfo();
        }

        /// <summary>
        /// Mappings the dossier search information.
        /// </summary>
        private static void MappingDossierSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.SubDossierId, s => s.ResolveUsing<XElementCustomResolver<long?>>().FromMember(source => source.Descendants(XName.Get("SubDossierId")).SingleOrDefault()))
                .ForMember(d => d.DossierId, s => s.ResolveUsing<XElementCustomResolver<long>>().FromMember(source => source.Descendants(XName.Get("DossierID")).SingleOrDefault()))
                .ForMember(d => d.ClickedTagIds, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("ClickedTagIDs")).SingleOrDefault()))
                .ForMember(d => d.ExcludedTagIds, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("ExcludedTagIDs")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the parliament history search information.
        /// </summary>
        private static void MappingParliamentHistorySearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.DocumentId, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DocID")).SingleOrDefault()))
                .ForMember(d => d.DocumentLinkTypeId, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DocLinkTypeID")).SingleOrDefault()))
                .ForMember(d => d.IsTopLevel, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsTopLevel")).SingleOrDefault()))
                .ForMember(d => d.ParliamentHistoryText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("PHSearch")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the search information.
        /// </summary>
        private static void MappingSourceSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.PublicationId, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("PublicationId")).SingleOrDefault()))
                .ForMember(d => d.Sources, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("PBBron")).SingleOrDefault()))
                .ForMember(d => d.SourceSelectedNodes, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("PBSelectedNodes")).SingleOrDefault()))
                .ForMember(d => d.SelectedCc, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("SelectedCC")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the basic search information.
        /// </summary>
        private static void MappingBasicSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.SearchText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("searchtext")).SingleOrDefault() ?? source.Descendants(XName.Get("SearchText")).SingleOrDefault()))
                .ForMember(d => d.SortBy, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("SortBy")).SingleOrDefault()))
                .ForMember(d => d.Breadcrumb, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("BreadCrumb")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the comprehensive search information.
        /// </summary>
        private static void MappingComprehensiveSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.NotText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("Nottext")).SingleOrDefault()))
                .ForMember(d => d.TitleText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("TitleText")).SingleOrDefault()))
                .ForMember(d => d.ComprehensiveSearchBreadcrumb, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSBreadcrumb")).SingleOrDefault()))
                .ForMember(d => d.AuthorText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSAuthorText")).SingleOrDefault()))
                .ForMember(d => d.IsExtended, s => s.ResolveUsing<XElementCustomResolver<bool>>().FromMember(source => source.Descendants(XName.Get("IsExtended")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the comprehensive search others information.
        /// </summary>
        private static void MappingComprehensiveOthersSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.IsExcludeThesaurus, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsExcludeThesaurus")).SingleOrDefault()))
                .ForMember(d => d.IsBooleanWildcard, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsBooleanWildCard")).SingleOrDefault()))
                .ForMember(d => d.DateFilterOption, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DatumPublicatie")).SingleOrDefault()))
                .ForMember(d => d.FromDate, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSFromDate")).SingleOrDefault()))
                .ForMember(d => d.ToDate, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSToDate")).SingleOrDefault()));
        }

        #endregion
    }
}
