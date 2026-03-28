using AutoMapper;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using AlertsPowerFilterAnalyzer.Alerts;

namespace AlertsPowerFilterAnalyzer.Mapping.AlertMapping
{
    public class SearchInfoMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            MappingBasicSearchInfo();
            MappingSearchInfo();
        }

        /// <summary>
        /// Mappings the search information.
        /// </summary>
        private static void MappingSearchInfo()
        {
            Mapper.CreateMap<DataRow, Alert>()
            .ForMember(d => d.SearchInfo, s => s.MapFrom(drRow => Mapper.Map<XElement, AlertSearchInformation>(XElement.Parse(drRow["SearchInfo"].ToString()))));
        }

        /// <summary>
        /// Mappings the basic search information.
        /// </summary>
        private static void MappingBasicSearchInfo()
        {
            Mapper.CreateMap<XElement, AlertSearchInformation>()
            .ForMember(d => d.IsExcludeThesaurus, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsExcludeThesaurus")).SingleOrDefault()))
            .ForMember(d => d.SearchText, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("searchtext")).SingleOrDefault() ?? source.Descendants(XName.Get("SearchText")).SingleOrDefault()))
            .ForMember(d => d.IsBooleanWildcard, s => s.ResolveUsing<XElementCustomResolver<string>>().FromMember(source => source.Descendants(XName.Get("IsBooleanWildCard")).SingleOrDefault()));

        }

        #endregion
    }
}