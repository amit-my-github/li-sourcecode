using AutoMapper;
using LI.WebApi.Models.Version1.Search;
using LI.WebApi.Models.Version2.Content;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Document mapping class
    /// </summary>
    public static class DocumentMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't optimize method")]
        public static void Configure()
        {
            Mapper.CreateMap<Model.BusinessModel.SearchV2.Document, Document>()
                .ForMember(dst => dst.PublicationDate, opt => opt.MapFrom(src => src.NumericPublicationDate))
                .ForMember(dst => dst.EnactmentDate, opt => opt.MapFrom(src => src.NumericEnactmentDate))
                .ForMember(dst => dst.DateAdded, opt => opt.MapFrom(src => src.NumericDateAdded))
                .ForMember(dest => dest.UrlWithAutoLogOnToken, opt => opt.Ignore())
                .ForMember(dest => dest.Subtitle, opt => opt.Ignore())
                .ForMember(dst => dst.SearchNumbers, opt => opt.MapFrom(src => src.SearchNumbers))
                .ForMember(dst => dst.SpecialFeatures, opt => opt.Ignore())
                .ForSourceMember(dst => dst.DisplaySummary, opt => opt.Ignore())
                .ForSourceMember(dst => dst.PublicationYear, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AuthorText, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Documents.DocumentMetadata, DocumentMetadata>()
                .ForMember(dst => dst.LawArea, opt => opt.Condition(src => src.LawArea != null && src.LawArea.Count > 0))
                .ForMember(dst => dst.Sources, opt => opt.Condition(src => src.Sources != null && src.Sources.Count > 0))
                .ForMember(dst => dst.Authors, opt => opt.Condition(src => src.Authors != null && src.Authors.Count > 0))
                .ForMember(dst => dst.DocumentTypes, opt => opt.Condition(src => src.DocumentTypes != null && src.DocumentTypes.Count > 0))
                .ForMember(dst => dst.SearchNumbers, opt => opt.Condition(src => src.SearchNumbers != null && src.SearchNumbers.Count > 0));
        }

        #endregion
    }
}