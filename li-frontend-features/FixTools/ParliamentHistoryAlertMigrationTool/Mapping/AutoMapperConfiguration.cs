using AutoMapper;

namespace ParliamentHistoryAlertMigrationTool.Mapping
{
    /// <summary>
    /// Automatic mapper configuration class
    /// </summary>
    public static class AutoMapperConfiguration
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            Mapper.Initialize(cgf => cgf.AddProfile(new DefaultProfile()));
        }

        #endregion
    }
}
