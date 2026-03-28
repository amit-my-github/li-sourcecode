using AutoMapper;
using LI.WebApi.Core.Common;
using LI.WebApi.Models.Version2.Alert;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Document mapping class
    /// </summary>
    public static class AlertMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public static void Configure()
        {
            Mapper.CreateMap<AlertRequest, Model.BusinessModel.Awareness.AlertRequest>()
                  .ForMember(dest => dest.Sort, opt => opt.MapFrom(src => src.Sort))
                  .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.Rows))
                  .ForMember(dest => dest.Start, opt => opt.MapFrom(src => src.Start))
                  .ForMember(dest => dest.SearchText, opt => opt.MapFrom(src => src.Q))
                  .ForMember(dst => dst.UserId, src => src.Ignore());
            Mapper.CreateMap<Model.BusinessModel.Awareness.AwarenessSentResponse, AlertViewsResponse>()
                  .ForMember(dest => dest.Count, opt => opt.MapFrom(src => src.TotalAwarenessSent))
                  .ForMember(dest => dest.Views, opt => opt.MapFrom(src => src.SentAlerts));
            Mapper.CreateMap<Model.BusinessModel.Awareness.SentAlert, AlertViewData>()
                  .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ViewId))
                  .ForMember(dest => dest.DocumentCount, opt => opt.MapFrom(src => src.Count))
                  .ForMember(dest => dest.EmailSentOn, opt => opt.MapFrom(src => src.TimeSent.HasValue ? DateTimeHelper.GetUniversalTime(src.TimeSent.Value) : string.Empty))
                  .ForSourceMember(src => src.ReplayAlertUrl, src => src.Ignore());
            Mapper.CreateMap<AlertReplayRequest, Models.Version1.Search.SearchRequest>()
                  .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.Rows))
                  .ForMember(dest => dest.Start, opt => opt.MapFrom(src => src.Start))
                  .ForMember(dest => dest.Fq, opt => opt.MapFrom(src => src.Fq))
                  .ForMember(dest => dest.Sort, src => src.Ignore())
                  .ForMember(dst => dst.Q, src => src.Ignore())
                  .ForMember(dst => dst.ShowSpecialFeature, src => src.Ignore())
                  .ForMember(dst => dst.DocumentId, src => src.Ignore())
                  .ForMember(dst => dst.Sf, src => src.Ignore());

        }

        #endregion
    }
}