using AutoMapper;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Library;
using LibraryCatalogUrl = LI.Model.BusinessModel.Library.LibraryCatalogUrl;

namespace LibraryCatalogReindexTool.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    /// <seealso cref="AutoMapper.Profile" />
    public class DefaultProfile : Profile
    {
        #region Method

        /// <summary>
        /// Configures this instance.
        /// </summary>
        protected override void Configure()
        {
            ConfigureLibraryCatalogMapping();
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the library catalog mapping.
        /// </summary>
        private static void ConfigureLibraryCatalogMapping()
        {
            Mapper.CreateMap<LibraryCatalogDTO, LibraryCatalogDetail>()
                .ForMember(dst => dst.Authors, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, scr => scr.Ignore())
                .ForSourceMember(src => src.MarkDeleted, scr => scr.Ignore())
                .ForMember(dst => dst.LawAreas, opt => opt.Ignore())
                .ForMember(dst => dst.Topics, opt => opt.Ignore())
                .ForMember(dst => dst.BookCode, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogUrlDTO, LibraryCatalogUrl>()
                .ForSourceMember(src => src.Id, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogId, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalog, scr => scr.Ignore());
        }

        #endregion
    }
}
