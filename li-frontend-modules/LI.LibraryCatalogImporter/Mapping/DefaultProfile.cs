using AutoMapper;
using LI.LibraryCatalogImporter.Parser.Data;
using LI.Model.BusinessModel.Library;
using LibraryCatalogInformation = LI.Model.BusinessModel.Library.LibraryCatalogInformation;
using LibraryCatalogUrl = LI.Model.BusinessModel.Library.LibraryCatalogUrl;

namespace LI.LibraryCatalogImporter.Mapping
{
    /// <summary>
    /// Default Profile class used for auto mapper.
    /// </summary>
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Override this method in a derived class and call the CreateMap method to associate that map with this profile.
        ///             Avoid calling the 
        /// <see cref="T:AutoMapper.Mapper" /> class from this method.
        /// </summary>
        protected override void Configure()
        {
            ConfigureLibraryCatalog();
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the library catalog.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureLibraryCatalog()
        {

            Mapper.CreateMap<LibraryCatalog, LibraryCatalogSaveRequest>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.Remark, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForMember(dst => dst.Action, opt => opt.Ignore())
                .ForMember(dst => dst.ActionByUserId, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dst => dst.CoverImageFile, opt => opt.MapFrom(src => src.CoverImageFile))
                .ForMember(dst => dst.Publisher, opt => opt.MapFrom(src => src.Publisher))
                .ForMember(dst => dst.DocumentType, opt => opt.MapFrom(src => src.DocumentType))
                .ForMember(dst => dst.Edition, opt => opt.MapFrom(src => src.Edition))
                .ForMember(dst => dst.Language, opt => opt.MapFrom(src => src.Language))
                .ForMember(dst => dst.SeriesNumber, opt => opt.MapFrom(src => src.SeriesNumber))
                .ForMember(dst => dst.SeriesName, opt => opt.MapFrom(src => src.SeriesTitle))
                .ForMember(dst => dst.Isbn, opt => opt.MapFrom(src => src.Isbn))
                .ForMember(dst => dst.IssueYear, opt => opt.MapFrom(src => src.IssueYear))
                .ForMember(dst => dst.Annotation, opt => opt.MapFrom(src => src.Annotation))
                .ForMember(dst => dst.NumberOfPages, opt => opt.MapFrom(dst => dst.NumberOfPages))
                .ForMember(dst => dst.OtherPublisher, opt => opt.MapFrom(dst => dst.AlternativePublisher))
                .ForMember(dst => dst.PublicationNumber, opt => opt.Ignore())
                .ForMember(dst => dst.Summary, opt => opt.MapFrom(dst => dst.Summary))
                .ForMember(dst => dst.Keywords, opt => opt.MapFrom(dst => dst.Keywords))
                .ForSourceMember(src => src.Authors, opt => opt.Ignore())
                .ForSourceMember(src => src.Urls, opt => opt.Ignore())
                .ForSourceMember(src => src.BookLocations, opt => opt.Ignore())
                .ForSourceMember(src => src.RowId, opt => opt.Ignore())
                .ForSourceMember(src => src.Bibiscode, opt => opt.Ignore())
                .ForSourceMember(src => src.CatalogNumber, opt => opt.Ignore())
                .ForSourceMember(src => src.LocationCode, opt => opt.Ignore())
                .ForSourceMember(src => src.ColumnName, opt => opt.Ignore())
                .ForMember(dst => dst.FileName, opt => opt.Ignore())
                .ForMember(dst => dst.FileLocation, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForMember(dst => dst.UserEmail, opt => opt.Ignore())
                .ForMember(dst => dst.IsDocumentFileUploaded, opt => opt.Ignore());
            Mapper.CreateMap<Parser.Data.LibraryCatalogInformation, LibraryCatalogInformation>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.BorrowedByUserId, opt => opt.Ignore())
                .ForMember(dst => dst.BorrowedOn, opt => opt.Ignore())
                .ForMember(dst => dst.DocumentId, opt => opt.Ignore())
                .ForMember(dst => dst.UserName, opt => opt.Ignore())
                .ForMember(dst => dst.Email, opt => opt.Ignore())
                .ForMember(dst => dst.Depot, opt => opt.Ignore());
            Mapper.CreateMap<Parser.Data.LibraryCatalogUrl, LibraryCatalogUrl>();

        }

        #endregion
    }
}