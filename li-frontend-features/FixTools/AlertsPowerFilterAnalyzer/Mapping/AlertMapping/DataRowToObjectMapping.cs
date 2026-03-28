using AlertsPowerFilterAnalyzer.Alerts;
using AutoMapper;
using System.Data;
using LI.BusinessLayer.Mapping.AlertMapping;

namespace AlertsPowerFilterAnalyzer.Mapping.AlertMapping
{
    /// <summary>
    /// Data row to object mapping class
    /// </summary>
    public class DataRowToObjectMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureBasicField();
        }

        /// <summary>
        /// Configures the basic field.
        /// </summary>
        private static void ConfigureBasicField()
        {
            Mapper.CreateMap<DataRow, Alert>()
                  .ForMember(d => d.AlertId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ID")))
                  .ForMember(d => d.AlertName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Name")))
                  .ForMember(d => d.SearchType, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SearchType")))
                  .ForMember(d => d.SendAlertEmail, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SendNotification")))
                  .ForMember(d => d.CompanyName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CompanyName")))
                  .ForMember(d => d.UserId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("UserId")))
                  .ForMember(d => d.UserName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("FullName")))
                  .ForMember(d => d.FilterQueriesItem, s => s.ResolveUsing<CustomResolverForFilter>().ConstructedBy(() => new CustomResolverForFilter("FilterQueries")));
        }

        #endregion
    }
}