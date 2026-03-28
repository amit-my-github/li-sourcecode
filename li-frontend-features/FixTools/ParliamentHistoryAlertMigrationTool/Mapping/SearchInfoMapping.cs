using AutoMapper;
using System.Linq;
using System.Xml.Linq;

namespace ParliamentHistoryAlertMigrationTool.Mapping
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
            MappingParliamentHistorySearchInfo();
        }

       
        /// <summary>
        /// Mappings the parliament history search information.
        /// </summary>
        private static void MappingParliamentHistorySearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
                .ForMember(d => d.SearchText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("SearchText")).SingleOrDefault()))
                .ForMember(d => d.DocumentId, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DocID")).SingleOrDefault()))
                .ForMember(d => d.DocumentLinkTypeId, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("DocLinkTypeID")).SingleOrDefault()))
                .ForMember(d => d.ParliamentHistoryText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("PHSearch")).SingleOrDefault()))
                .ForMember(d => d.Breadcrumb, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("BreadCrumb")).SingleOrDefault()));
        }

       
        #endregion
    }
}
