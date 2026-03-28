using System.Data;
using AutoMapper;
using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Data Row To Library Book Purchased Report Mapping Class
    /// </summary>
    public static class DataRowToLibraryBookPurchasedReportMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public static void Configure()
        {
            Mapper.CreateMap<DataRow, LibraryBookPurchasedReportDetails>()
                .ForMember(d => d.PurchasedDate, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("PurchasedDate")))
                .ForMember(d => d.Source, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Source")))
                .ForMember(d => d.Isbn, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Isbn")))
                .ForMember(d => d.Price, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Price")))
                .ForMember(d => d.License, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("License")))
                .ForMember(d => d.Reference, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Reference")))
                .ForMember(d => d.PublicationNumber, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("PublicationNumber")))
                .ForMember(d => d.SapIdSoldTo, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SAPIdSoldTo")))
                .ForMember(d => d.SapIdBilling, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SAPIdBilling")))
                .ForMember(d => d.SapIdContactPerson, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SAPIdContactPerson")))
                .ForMember(d => d.Name, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Name")))
                .ForMember(d => d.SapId, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("SAPId")))
                .ForMember(d => d.ContactPersonName, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("ConPerName")))
                .ForMember(d => d.Address, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Address")))
                .ForMember(d => d.Postcode, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Postcode")))
                .ForMember(d => d.City, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("City")))
                .ForMember(d => d.PhoneNo, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("PhoneNo")))
                .ForMember(d => d.TotalAmount, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("TotalAmount")))
                .ForMember(d => d.NetAmount, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("NetAmount")))
                .ForMember(d => d.AddedFrom, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("AddedFrom")))
                .ForMember(d => d.Email, s => s.ResolveUsing<DataRowCustomResolver>().ConstructedBy(() => new DataRowCustomResolver("Email")))
                .ForMember(d => d.FormattedDate, s => s.Ignore());

        }

        #endregion
    }
}