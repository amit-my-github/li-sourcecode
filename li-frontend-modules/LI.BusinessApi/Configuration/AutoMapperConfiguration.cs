using AutoMapper;

namespace LI.BusinessApi.Configuration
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
            Mapper.Initialize(cgf =>
                {
                    cgf.AddProfile(new BusinessLayer.Mapping.DefaultProfile());
                });
        }

        #endregion
    }
}
