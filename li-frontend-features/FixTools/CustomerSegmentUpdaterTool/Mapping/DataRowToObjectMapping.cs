using AutoMapper;
using CustomerSegmentUpdaterTool.Mapping;
using System.Data;
using CustomerSegmentUpdaterTool;

namespace LI.BusinessLayer.Mapping.AlertMapping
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
            Mapper.CreateMap<DataRow, CustomerSegmentInfo>()
                .ForMember(d => d.CompanyId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CompanyId")))
                .ForMember(d => d.CompanyName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Name")))
                .ForMember(d => d.CustomerSegment, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CustomerSegment")))
                .ForMember(d => d.CustomerSegmentUnit, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CustomerSegmentUnit")));

        }

        #endregion
    }
}
