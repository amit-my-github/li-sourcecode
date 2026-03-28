using AutoMapper;
using System.Data;

namespace EmailDomainUpdaterTool.Mapping
{
    /// <summary>
    /// Data row to object mapping class
    /// </summary>
    public static class DataRowToObjectMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureField();
        }

        /// <summary>
        /// Configures the field.
        /// </summary>
        private static void ConfigureField()
        {
            Mapper.CreateMap<DataRow, EmailDomainInfo>()
                .ForMember(d => d.UserId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("UserId")))
                .ForMember(d => d.Email, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Email")));
        }

        #endregion
    }
}
