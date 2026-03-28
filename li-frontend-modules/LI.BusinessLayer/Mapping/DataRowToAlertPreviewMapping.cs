using AutoMapper;
using System.Data;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Data Row To Alert Preview Mapping Class
    /// </summary>
    public static class DataRowToAlertPreviewMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public static void Configure()
        {
            Mapper.CreateMap<DataRow, Awareness.Data.AlertDataRowToObjectModel>()

                .ForMember(d => d.TotalMailSent, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("AlertsSent")))
                .ForMember(d => d.CompanyAccessRights, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("CompanyAccessRights")))
                .ForMember(d => d.DateCreated, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("DateCreated")))
                .ForMember(d => d.DateModified, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("DateModified")))
                .ForMember(d => d.EmailText, s => s.Ignore())
                .ForMember(d => d.Frequency, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Frequency")))
                .ForMember(d => d.IsSeparateCc, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("isSeparateCC")))
                .ForMember(d => d.LastAlertSendDate, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("LastAlertSendDate")))
                .ForMember(d => d.AlertName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Name")))
                .ForMember(d => d.NoAlertToOwner, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("NoAlertToOwner")))
                .ForMember(d => d.Owner, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Owner")))
                .ForMember(d => d.Remarks, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Remarks")))
                .ForMember(d => d.SearchInfoXml, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SearchInfo")))
                .ForMember(d => d.SearchType, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SearchType")))
                .ForMember(d => d.IsSendAlertEmail, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SendAlertEmail")))
                .ForMember(d => d.SiteName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SiteName")))
                .ForMember(d => d.ToMeSharedAsDepartment, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ToMeSharedAsDept")))
                .ForMember(d => d.ToMeSharedAsUser, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ToMeSharedAsUser")))
                .ForMember(d => d.TotalDepartmentShared, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("TotalDeptShared")))
                .ForMember(d => d.TotalUserShared, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("TotalUserShared")))
                .ForMember(d => d.SharingTypeId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("TypeID")))
                .ForMember(d => d.OwnerUserId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("UserID")));
        }

        #endregion
    }
}