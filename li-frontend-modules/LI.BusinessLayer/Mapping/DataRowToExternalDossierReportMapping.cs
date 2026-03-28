using System.Data;
using AutoMapper;
using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Data row to external dossier report mapping class
    /// </summary>
    public static class DataRowToExternalDossierReportMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            Mapper.CreateMap<DataRow, ExternalDossierReport>()
                .ForMember(d => d.Id, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ID")))
                .ForMember(d => d.CompanyName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("COMPANYNAME")))
                .ForMember(d => d.Owner, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("OWNERNAME")))
                .ForMember(d => d.DossierName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("DOSSIERNAME")))
                .ForMember(d => d.ApprovalStatus, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("APPROVALSTATUS")))
                .ForMember(d => d.SharedUserEmail, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SHAREDUSEREMAIL"))); 
        }

        #endregion
    }
}