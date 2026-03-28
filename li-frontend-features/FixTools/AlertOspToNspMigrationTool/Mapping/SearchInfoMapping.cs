using AutoMapper;
using System.Linq;
using System.Xml.Linq;

namespace AlertOspToNspMigrationTool.Mapping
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
            MappingComprehensiveSearchInfo();
        }

        /// <summary>
        /// Mappings the basic search information.
        /// </summary>
        private static void MappingBasicSearchInfo()
        {
            Mapper.CreateMap<XElement, SearchInformation>()
                .ForMember(d => d.SearchText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("searchtext")).SingleOrDefault() ?? source.Descendants(XName.Get("SearchText")).SingleOrDefault()))
                .ForMember(d => d.SortBy, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("SortBy")).SingleOrDefault()))
                .ForMember(d => d.Breadcrumb, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("BreadCrumb")).SingleOrDefault()));
        }

        /// <summary>
        /// Mappings the comprehensive search information.
        /// </summary>
        private static void MappingComprehensiveSearchInfo()
        {
            Mapper.CreateMap<XElement, SearchInformation>()
                .ForMember(d => d.NotText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("Nottext")).SingleOrDefault()))
                .ForMember(d => d.TitleText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("TitleText")).SingleOrDefault()))
                .ForMember(d => d.ComprehensiveSearchBreadcrumb, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSBreadcrumb")).SingleOrDefault()))
                .ForMember(d => d.AuthorText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSAuthorText")).SingleOrDefault()))
                .ForMember(d => d.IsExtended, s => s.ResolveUsing<XElementCustomResolver<bool>>().FromMember(source => source.Descendants(XName.Get("IsExtended")).SingleOrDefault()))
                .ForMember(d => d.IsExcludeThesaurus, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsExcludeThesaurus")).SingleOrDefault()))
                .ForMember(d => d.IsBooleanWildcard, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsBooleanWildCard")).SingleOrDefault()))
                .ForMember(d => d.DateFilterOption, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DatumPublicatie")).SingleOrDefault()))
                .ForMember(d => d.FromDate, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSFromDate")).SingleOrDefault()))
                .ForMember(d => d.ToDate, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("CSToDate")).SingleOrDefault()));
        }

        #endregion
    }
}
