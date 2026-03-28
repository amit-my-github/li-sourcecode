using AutoMapper;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Override this method in a derived class and call the CreateMap method to associate that map with this profile. Avoid calling the <see cref="T:AutoMapper.Mapper" /> class from this method.
        /// </summary>
        protected override void Configure()
        {
            SourcesMapping.Configure();
            DocumentMapping.Configure();
            CustomerSubscriptionMapping.Configure();
            AlertMapping.Configure();
            LibraryMapping.Configure();
            SpecialFeatureLinkMapping.Configure();

            //Configuration validation - NOTHING SHOULD BE PUT AFTER THIS LINE
            Mapper.AssertConfigurationIsValid();
        }

        #endregion
    }
}