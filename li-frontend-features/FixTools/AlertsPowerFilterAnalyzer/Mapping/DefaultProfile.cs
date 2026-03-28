using AutoMapper;

namespace AlertsPowerFilterAnalyzer.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    public class DefaultProfile : Profile
    {
        /// <summary>
        /// Configures this instance.
        /// </summary>
        protected override void Configure()
        {
            AlertMapping.DataRowToObjectMapping.Configure();
            AlertMapping.SearchInfoMapping.Configure();
            //Configuration validation
            Mapper.AssertConfigurationIsValid();
        }
        
    }
}