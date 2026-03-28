using AutoMapper;

namespace LI.AlertsSelector.Mapping
{
    /// <summary>
    /// Automatic mapper configuration class
    /// </summary>
    public static class AutoMapperConfiguration
    {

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

    }
}