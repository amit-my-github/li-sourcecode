using AutoMapper;
using LI.WebApi.Models.Version2.Digibieb;
using LibrarySource = LI.Model.BusinessModel.Digibieb.LibrarySource;
using LibrarySourceResponse = LI.Model.BusinessModel.Digibieb.LibrarySourceResponse;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Library mapping class
    /// </summary>
    public static class LibraryMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureLibrarySourceListRequestModel();
            ConfigureLibrarySourceListResponseModel();
        }

        /// <summary>
        /// Configures the library source list request model.
        /// </summary>
        private static void ConfigureLibrarySourceListRequestModel()
        {
            Mapper.CreateMap<LibrarySourceRequest, Model.BusinessModel.Digibieb.LibrarySourceRequest>()
                .ForMember(dst => dst.StartOffset, opt => opt.MapFrom(src => src.Start))
                .ForMember(dst => dst.SearchText, opt => opt.MapFrom(src => src.Q))
                .ForMember(dst => dst.UserId, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the library source list response model.
        /// </summary>
        private static void ConfigureLibrarySourceListResponseModel()
        {
            Mapper.CreateMap<LibrarySource, Models.Version2.Digibieb.LibrarySource>()
                .ForMember(dst => dst.DateAdded, opt => opt.MapFrom(src => src.NumericDateAdded));

            Mapper.CreateMap<LibrarySourceResponse, Models.Version2.Digibieb.LibrarySourceResponse>()
                .ForSourceMember(src => src.Status, src => src.Ignore());
        }
        #endregion
    }
}