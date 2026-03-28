using AutoMapper;

namespace ParliamentHistoryAlertMigrationTool.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    /// <seealso cref="Profile" />
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        protected override void Configure()
        {
            SearchInfoMapping.Configure();
            Mapper.AssertConfigurationIsValid();
        }

        #endregion
    }
}
