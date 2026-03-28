using AutoMapper;
using LI.BusinessLayer.Document.Data;
using LI.Services.DataContracts;

namespace LI.Services.Mapping
{
	/// <summary>
	/// Default profile class
	/// </summary>
	/// <seealso cref="Profile" />
	public class DefaultProfile : Profile
	{
		#region Methods

		/// <summary>
		/// Configure mapping
		/// </summary>
		protected override void Configure()
		{
			ConfigureMapping();
			//Configuration validation
			Mapper.AssertConfigurationIsValid();
		}

		/// <summary>
		/// Configures the mapping.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
		private static void ConfigureMapping()
		{
			Mapper.CreateMap<DocumentData, Model.BusinessModel.Documents.DocumentData>();
			Mapper.CreateMap<Model.BusinessModel.Documents.DocumentData, DocumentData>();

			Mapper.CreateMap<DocumentOpenRequest, DocumentContentRequest>()
				.ForSourceMember(src => src.SubSiteCode, scr => scr.Ignore())
				.ForSourceMember(src => src.UiCultureCode, scr => scr.Ignore());

			Mapper.CreateMap<DocumentOpenRequest, DocumentCheckRequest>()
				.ForSourceMember(src => src.DocumentData, scr => scr.Ignore())
				.ForSourceMember(src => src.OpenFrom, scr => scr.Ignore())
				.ForSourceMember(src => src.DocumentIndex, scr => scr.Ignore())
				.ForSourceMember(src => src.SearchText, scr => scr.Ignore())
				.ForSourceMember(src => src.IsFromAwareness, scr => scr.Ignore())
				.ForSourceMember(src => src.AlertId, scr => scr.Ignore())
				.ForSourceMember(src => src.ApplicationName, scr => scr.Ignore())
				.ForSourceMember(src => src.RequestId, scr => scr.Ignore())
				.ForSourceMember(src => src.IsRequestedFromPdfTron, scr => scr.Ignore())
				.ForSourceMember(src => src.ForceWithoutFallback, scr => scr.Ignore())
				.ForSourceMember(src => src.IpAddressOfUser, scr => scr.Ignore())
				.ForSourceMember(src => src.WoltersKluwerTracker, scr => scr.Ignore())
				.ForSourceMember(src => src.EnableHighlighting, scr => scr.Ignore())
				.ForSourceMember(src => src.Fragment, scr => scr.Ignore())
				.ForSourceMember(src => src.StartByteRange, scr => scr.Ignore())
				.ForSourceMember(src => src.EndByteRange, scr => scr.Ignore())
				.ForSourceMember(src => src.IsBooleanWildcardSearch, scr => scr.Ignore())
				.ForSourceMember(src => src.SubSiteCode, scr => scr.Ignore())
				.ForSourceMember(src => src.UiCultureCode, scr => scr.Ignore());

			Mapper.CreateMap<DocumentContentResponse, DocumentOpenResponse>();
			Mapper.CreateMap<DocumentCheckResponse, FallbackStatusResponse>();
			Mapper.CreateMap<Citations, Model.BusinessModel.Dossier.Citations>();
		}

		#endregion
	}
}
