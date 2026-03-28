using CsvHelper.Configuration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Library Book Purchased Report Map Class
    /// </summary>

    public sealed class LibraryBookPurchasedReportMap : ClassMap<LibraryBookPurchasedReportDetails>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookPurchasedReportMap"/> class.
        /// </summary>
        public LibraryBookPurchasedReportMap()
        {

            Map(m => m.FormattedDate).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportPurchasedDateHeader, CultureCode.DutchNetherlands));
            Map(m => m.Source).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportTitleHeader, CultureCode.DutchNetherlands));
            Map(m => m.Isbn).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportIsbnHeader, CultureCode.DutchNetherlands));
            Map(m => m.Price).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportPriceHeader, CultureCode.DutchNetherlands));
            Map(m => m.License).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportOrderQuantityHeader, CultureCode.DutchNetherlands));
            Map(m => m.Reference).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportReferenceHeader, CultureCode.DutchNetherlands));
            Map(m => m.PublicationNumber).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportExternalCodeHeader, CultureCode.DutchNetherlands));
            Map(m => m.SapIdSoldTo).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdSoldToHeader, CultureCode.DutchNetherlands));
            Map(m => m.SapIdBilling).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdBillingHeader, CultureCode.DutchNetherlands));
            Map(m => m.Name).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyHeader, CultureCode.DutchNetherlands));
            Map(m => m.SapId).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdHoldingHeader, CultureCode.DutchNetherlands));
            Map(m => m.ContactPersonName).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportContactPersonHeader, CultureCode.DutchNetherlands));
            Map(m => m.Email).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportEmailHeader, CultureCode.DutchNetherlands));
            Map(m => m.Address).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyAddressHeader, CultureCode.DutchNetherlands));
            Map(m => m.Postcode).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportPostcodeHeader, CultureCode.DutchNetherlands));
            Map(m => m.City).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportCityHeader, CultureCode.DutchNetherlands));
            Map(m => m.PhoneNo).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyPhoneHeader, CultureCode.DutchNetherlands));
            Map(m => m.AddedFrom).Name(TextResourceManager.GetResource(TextResourceKeys.SalesReportTransactionTypeHeader, CultureCode.DutchNetherlands));
            Map(m => m.TotalAmount).Name(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTotalAmount, CultureCode.DutchNetherlands));
            Map(m => m.NetAmount).Name(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebNetAmount, CultureCode.DutchNetherlands));
        }
    }
}