using AutoMapper;

namespace LI.WebApi.Core.Mapping
{
    /// <summary>
    /// Automapper Configuration class.
    /// </summary>
    public static class AutoMapperConfiguration
    {
        #region Methods

        /// <summary>
        /// Initialization of Automapper profile.
        /// </summary>
        public static void Configure()
        {
            Mapper.Initialize(cfg => cfg.AddProfile(new DefaultProfile()));
        }

        #endregion
    }
}