using AutoMapper;
using LI.WebApi.Models.Version1.Search.SpecialFeature;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Special feature link mapping class
    /// </summary>
    public static class SpecialFeatureLinkMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't optimize method")]
        public static void Configure()
        {
            Mapper.CreateMap<Model.BusinessModel.Documents.SpecialFeatureLink, SpecialFeatureLink>()
                .ForMember(dst => dst.Key, opt => opt.MapFrom(src => src.Name))
                .ForMember(dst => dst.Label, opt => opt.MapFrom(src => src.DisplayLabel));
        }

        #endregion
    }
}