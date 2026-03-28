using AutoMapper;
using System.Data;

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
            ConfigureBasicField();
            ConfigureUserDataField();
            ConfigureDateField();
            ConfigureSearchField();
            ConfigureSettingField();
            ConfigureSiteField();
            ConfigureMailField();
        }

        /// <summary>
        /// Configures the basic field.
        /// </summary>
        private static void ConfigureBasicField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                  .ForMember(d => d.AlertId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ID")))
                  .ForMember(d => d.Name, s => s.ResolveUsing<DataRowCustomResolver>())
                  .ForMember(d => d.SearchType, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SearchType")))
                  .ForMember(d => d.CopyTo, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CopyTo")))
                  .ForMember(d => d.Remarks, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("remarks")))
                  .ForMember(d => d.MarkDeleted, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("MarkDeleted")));
        }

        /// <summary>
        /// Configures the user data field.
        /// </summary>
        private static void ConfigureUserDataField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                .ForMember(d => d.Email, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Email")))
                .ForMember(d => d.CompanyId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CompID")))
                .ForMember(d => d.UserId, s => s.ResolveUsing<DataRowCustomResolver>());
        }

        /// <summary>
        /// Configures the date field.
        /// </summary>
        private static void ConfigureDateField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                  .ForMember(d => d.DateCreated, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SaveDate")))
                  .ForMember(d => d.LastSearchDate, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("LastSearchDate")))
                  .ForMember(d => d.DateModified, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("DateModified")))
                  .ForMember(d => d.CriteriaModifiedOn, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CriteriaModifiedOn")));
        }

        /// <summary>
        /// Configures the search field.
        /// </summary>
        private static void ConfigureSearchField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                .ForMember(d => d.FilterQueriesItem, s => s.ResolveUsing<CustomResolverForFilter>().ConstructedBy(() => new CustomResolverForFilter("FilterQueries", "fq")))
                .ForMember(d => d.ExcludedFilterQueries, s => s.ResolveUsing<CustomResolverForFilter>().ConstructedBy(() => new CustomResolverForFilter("FilterQueries", "nofq")))
                .ForMember(d => d.PastPreSelectionProfileData, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("PastPreselectionProfileData")));
        }

        /// <summary>
        /// Configures the setting field.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSettingField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                  .ForMember(d => d.IsExternalPreSelectionProfileUsed, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("IsExternalPreSelectionProfileUsed")))
                  .ForMember(d => d.NoAlertToOwner, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("NoAlertToOwner")))
                  .ForMember(d => d.Frequency, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Frequency")))
                  .ForMember(d => d.Active, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Active")))
                  .ForMember(d => d.Day, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Day")))
                  .ForMember(d => d.IsSeparateCc, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("IsSeparateCC")));
        }

        /// <summary>
        /// Configures the site field.
        /// </summary>
        private static void ConfigureSiteField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                  .ForMember(d => d.SiteId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SiteID")))
                  .ForMember(d => d.SiteCode, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SiteCode")));
        }

        /// <summary>
        /// Configures the mail field.
        /// </summary>
        private static void ConfigureMailField()
        {
            Mapper.CreateMap<DataRow, Model.BusinessModel.Awareness.Alert>()
                  .ForMember(d => d.ConnectedWithNewsletter, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ConnetedWithNewsletter")))
                  .ForMember(d => d.SendAlertEmail, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SendAlertEmail")));
        }

        #endregion
    }
}
