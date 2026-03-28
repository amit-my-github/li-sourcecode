using AutoMapper;

namespace AlertOspToNspMigrationTool.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    /// <seealso cref="AutoMapper.Profile" />
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        protected override void Configure()
        {
            SearchInfoMapping.Configure();
            //Configuration validation
            Mapper.AssertConfigurationIsValid();
        }

        #endregion
    }
}
