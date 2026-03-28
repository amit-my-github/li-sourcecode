using AutoMapper;

namespace LI.Services.Mapping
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
                cgf.AddProfile(new DefaultProfile());
            });
        }

        #endregion
    }
}
