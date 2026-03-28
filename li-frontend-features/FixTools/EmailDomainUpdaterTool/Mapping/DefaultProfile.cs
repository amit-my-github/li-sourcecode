using AutoMapper;

namespace EmailDomainUpdaterTool.Mapping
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
            EmailDomainMapping.Configure();
            Mapper.AssertConfigurationIsValid();
        }

        #endregion
    }
}
