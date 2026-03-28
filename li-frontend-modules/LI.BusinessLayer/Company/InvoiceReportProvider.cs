using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Invoice;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Invoice report provider class
    /// </summary>
    public class InvoiceReportProvider : BusinessBase, IInvoiceReportProvider
    {
        #region Member variables

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private readonly IAccessRightsDetailRepository _accessRightsDetailRepository;

        /// <summary>
        /// The export invoice report provider
        /// </summary>
        private readonly IExportInvoiceReportProvider _exportInvoiceReportProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoiceReportProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightsDetailRepository">The access rights detail repository.</param>
        /// <param name="exportInvoiceReportProvider">The export invoice report provider.</param>
        public InvoiceReportProvider(string subSiteCode, IAccessRightsDetailRepository accessRightsDetailRepository, IExportInvoiceReportProvider exportInvoiceReportProvider)
        {
            _accessRightsDetailRepository = accessRightsDetailRepository;
            _exportInvoiceReportProvider = exportInvoiceReportProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _exportInvoiceReportProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportInvoiceReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the invoice report.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns invoices 
        /// </returns>
        public ReportResponse GetReport(int startOffset)
        {
            ReportResponse response = null;
            var reportDetail = _accessRightsDetailRepository.GetInvoiceReportData(startOffset, ConfigurationParameter.PageSizeForAdminModule);
            if (reportDetail != null)
            {
                response = new ReportResponse
                {
                    TotalResult = _accessRightsDetailRepository.GetInvoiceReportCount()
                };
                response.Invoices.AddRange(Mapper.Map<ICollection<AccessRightDetailDTO>, ICollection<InvoiceReportItem>>(reportDetail));
            }
            return response;
        }

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>Byte array of invoices</returns>
        public byte[] Export()
        {
            return _exportInvoiceReportProvider.Export();
        }
     
        #endregion
    }
}
