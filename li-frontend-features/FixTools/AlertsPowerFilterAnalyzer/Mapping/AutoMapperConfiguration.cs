using AutoMapper;

namespace AlertsPowerFilterAnalyzer.Mapping
{
    /// <summary>
    /// Automatic mapper configuration class
    /// </summary>
    public class AutoMapperConfiguration
    {
        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            Mapper.Initialize(cgf => cgf.AddProfile(new DefaultProfile()));
        } 
    }
}