using AutoMapper;

namespace CustomerSegmentUpdaterTool.Mapping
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
            CustomerSegmentMapping.Configure();
            Mapper.AssertConfigurationIsValid();
        }

        #endregion
    }
}
