using AutoMapper;
using LI.Data.Entity;
using LI.Model.BusinessModel.Performance;

namespace LI.PerformanceMetricDataCollector.Mapping
{
    /// <summary>
    /// Default Profile class used for auto mapper.
    /// </summary>
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Override this method in a derived class and call the CreateMap method to associate that map with this profile.
        /// </summary>
        protected override void Configure()
        {
            ConfigureNewRelicPerformanceModule();
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the new relic transaction.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNewRelicPerformanceModule()
        {
            Mapper.CreateMap<PerformanceMetricDetailResponse, PerformanceMetricDetail>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.PerformanceMetric, opt => opt.Ignore());
        }

        #endregion
    }
}