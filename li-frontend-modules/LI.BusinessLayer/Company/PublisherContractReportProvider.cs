using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher contract report provider class
    /// </summary>
    public class PublisherContractReportProvider : BusinessBase, IPublisherContractReportProvider
    {
        #region Member variables

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The publisher contract
        /// </summary>
        private readonly IPublisherContractRepository _publisherContractRepository;

        /// <summary>
        /// The publisher contract report generator
        /// </summary>
        private readonly IPublisherContractReportGenerator _publisherContractReportGenerator;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublicationAccessReportExport class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="publisherContractReportGenerator">The publisher contract report generator.</param>
        /// <param name="publisherContractRepository">The publisher contract repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public PublisherContractReportProvider(string subSiteCode, IPublicationTitlesRepository publicationTitlesRepository, IPublisherContractReportGenerator publisherContractReportGenerator, IPublisherContractRepository publisherContractRepository, ICompanyRepository companyRepository)
        {
            _publicationTitlesRepository = publicationTitlesRepository;
            _publisherContractReportGenerator = publisherContractReportGenerator;
            _publisherContractRepository = publisherContractRepository;
            _companyRepository = companyRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        public byte[] Export(PublisherContractReportRequest requestData)
        {
            if (requestData == null) { return new byte[0]; }
            ICollection<PublisherContractReportData> exportData = GetExportData(requestData.CompanyId, requestData.SubSiteId);
            return _publisherContractReportGenerator.Export(exportData);
        }


        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Contract list
        /// </returns>
        private ICollection<PublisherContractReportData> GetExportData(int companyId, int subSiteId)
        {
            _publicationTitlesRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var exportList = new List<PublisherContractReportData>();
            var exportData = _publicationTitlesRepository.GetExportData(companyId, subSiteId);
            if (!exportData.HasData()) { return exportList; }
            var publisherIds = exportData.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Publisher")).Select(x => x.Field<int>("PublisherId")).Distinct().ToList();
            exportData = ProcessExportData(companyId, subSiteId, publisherIds, exportData);
            foreach (var item in publisherIds)
            {
                var safeloop = item;
                var publishers = exportData.Tables[0].AsEnumerable().Where(x => x.Field<int>("PublisherId") == safeloop).Select(x => new PublisherContractReportData { Name = x.Field<string>("Publisher"), Code = x.Field<string>("AccessCode"), AccessCodeId = x.Field<int>("AccessCodeId"), Title = x.Field<string>("Title"), StartDate = x["StartDate"] != DBNull.Value ? DateTime.Parse(x["StartDate"].ToString(), CultureInfo.InvariantCulture) : (DateTime?)null, EndDate = x["EndDate"] != DBNull.Value ? DateTime.Parse(x["EndDate"].ToString(), CultureInfo.InvariantCulture) : (DateTime?)null }).ToList();
                var groupResults = publishers.GroupBy(p => new { p.AccessCodeId, p.Name, p.Code, p.StartDate, p.EndDate }, p => p.Title, (key, g) => new PublisherContractReportData { AccessCodeId = key.AccessCodeId, Title = string.Join(",", g), Name = key.Name, Code = key.Code, StartDate = key.StartDate, EndDate = key.EndDate });
                exportList.AddRange(groupResults);
            }

            return SortList(exportList);
        }

        /// <summary>
        /// Processes the export data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="exportData">The export data.</param>
        /// <returns>
        /// Returns export data
        /// </returns>
        private DataSet ProcessExportData(int companyId, int subSiteId, ICollection<int> publisherIds, DataSet exportData)
        {
            _publisherContractRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (publisherIds.HasItem())
            {
                var publisherData = _publisherContractRepository.GetPublisherContract(companyId, subSiteId, publisherIds);
                var companyContractData = _companyRepository.GetCompanyContractDetail(companyId);
                if (publisherData.HasData())
                {
                    foreach (DataRow dtRow in exportData.Tables[0].Rows)
                    {
                        var safeloop = dtRow;
                        var startDate = publisherData.Tables[0].AsEnumerable().Where(x => x.Field<int>("PublisherID") == safeloop.Field<int>("PublisherID")).Select(x => x.Field<DateTime?>("StartDate")).FirstOrDefault();
                        var endDate = publisherData.Tables[0].AsEnumerable().Where(x => x.Field<int>("PublisherID") == safeloop.Field<int>("PublisherID")).Select(x => x.Field<DateTime?>("EndDate")).FirstOrDefault();
                        if (dtRow["StartDate"] == DBNull.Value)
                        {
                            if (startDate == null)
                            {
                                dtRow["StartDate"] = companyContractData.Contract_Start;
                            }
                            else
                            {
                                dtRow["StartDate"] = startDate;
                            }
                        }
                        if (dtRow["EndDate"] == DBNull.Value)
                        {
                            if (endDate == null)
                            {
                                dtRow["EndDate"] = companyContractData.Contract_End;
                            }
                            else
                            {
                                dtRow["EndDate"] = endDate;
                            }
                        }
                    }
                    exportData.AcceptChanges();
                }
            }

            return exportData;

        }

        /// <summary>
        /// Sorts the list.
        /// </summary>
        /// <param name="exportList">The export list.</param>
        /// <returns>
        /// Returns sorted export list
        /// </returns>
        private static List<PublisherContractReportData> SortList(List<PublisherContractReportData> exportList)
        {
            var sortList = new List<PublisherContractReportData>();
            var filterOtherSources = exportList.Where(x => x.Name == Core.Common.Constants.PublisherContract.AlternativeValue).Select(x => x).ToList();
            var filterSources = exportList.Where(x => x.Name != Core.Common.Constants.PublisherContract.AlternativeValue).Select(x => x).ToList();
            if (filterSources.HasItem())
            {
                sortList.AddRange(filterSources);
            }
            if (filterOtherSources.HasItem())
            {
                sortList.AddRange(filterOtherSources);
            }
            return sortList;
        }

        #endregion
    }
}