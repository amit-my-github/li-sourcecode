using AutoMapper;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report data provider class
    /// </summary>
    public class NpsReportDataProvider : BusinessBase, INpsReportDataProvider
    {
        #region Member variables

        /// <summary>
        /// The NPS feedback campaign unit of work
        /// </summary>
        private readonly INpsFeedbackCampaignUnitOfWork _npsFeedbackCampaignUnitOfWork;

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportDataProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsFeedbackCampaignUnitOfWork">The NPS feedback campaign unit of work.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public NpsReportDataProvider(string subSiteCode, INpsFeedbackCampaignUnitOfWork npsFeedbackCampaignUnitOfWork, ICompanyListProvider companyListProvider, ISolrSearcher solrSearcher)
        {
            _npsFeedbackCampaignUnitOfWork = npsFeedbackCampaignUnitOfWork;
            _companyListProvider = companyListProvider;
            _solrSearcher = solrSearcher;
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
            _companyListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the NPS monthly report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns nps monthly data
        /// </returns>
        public ICollection<NpsMonthlyReportData> GetNpsMonthlyReportData(NpsReportRequest request)
        {
            var npsMonthlyReportDataList = new List<NpsMonthlyReportData>();
            if (request != null)
            {
                var isCompanyExist = SetCompanyIds(request);
                if (isCompanyExist)
                {
                    _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var npsMonthlyDataStatics = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignStatisticRepository.GetNetPromoterScoreMonthlyData(request.CompanyIds, request.ReportYear, FeedbackCampaignCode.NPS);
                    var npsMonthlyData = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetNetPromoterScoreMonthlyData(request.CompanyIds, request.ReportYear, FeedbackCampaignCode.NPS);
                    if (npsMonthlyDataStatics.HasData() || npsMonthlyData.HasData())
                    {
                        var monthCount = 12;
                        if (request.ReportYear == DateTime.Now.Year)
                        {
                            monthCount = DateTime.Now.Month;
                        }
                        var staticsMonths = npsMonthlyDataStatics.Tables[0].AsEnumerable().Select(x => x.Field<int>("CampaignMonth")).ToList();
                        var campaignMonths = npsMonthlyData.Tables[0].AsEnumerable().Select(x => x.Field<int>("CampaignMonth")).ToList();
                        var npsMonthlyDataStaticsList = npsMonthlyDataStatics.Tables[0].AsEnumerable().ToList();
                        var npsMonthlyDataList = npsMonthlyData.Tables[0].AsEnumerable().ToList();
                        var rowNumber = 0;
                        var campaignRowNumber = 0;
                        for (short i = 1; i <= monthCount; i++)
                        {
                            var npsMonthlyReportData = new NpsMonthlyReportData();
                            if (staticsMonths.Contains(i))
                            {
                                npsMonthlyReportData = SetNpsMonthlyStatics(npsMonthlyDataStaticsList[rowNumber]);
                                if (campaignMonths.Contains(i))
                                {
                                    SetNpsMonthlyData(npsMonthlyDataList[campaignRowNumber], npsMonthlyReportData);
                                    campaignRowNumber++;
                                }
                                else
                                {
                                    SetNullDataForNpsCampaign(npsMonthlyReportData);
                                }
                                rowNumber++;
                            }
                            else if (campaignMonths.Contains(i))
                            {
                                SetNpsMonthlyData(npsMonthlyDataList[campaignRowNumber], npsMonthlyReportData);
                                SetNullDataForNpsCampaignStatistics(npsMonthlyReportData);
                                campaignRowNumber++;
                            }
                            else
                            {
                                var monthList = CultureHelper.GetMonthNames(UiCultureCode, new List<short> { i });
                                npsMonthlyReportData.Month = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(monthList[i]);
                                SetNullDataForNpsCampaignStatistics(npsMonthlyReportData);
                                SetNullDataForNpsCampaign(npsMonthlyReportData);
                            }
                            npsMonthlyReportDataList.Add(npsMonthlyReportData);
                        }
                    }
                }
            }
            return npsMonthlyReportDataList;
        }

        /// <summary>
        /// Gets the NPS responses report data.
        /// </summary>
        /// <param name="npsReportRequest">The NPS report request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsReportResponse GetNpsResponsesReportData(NpsReportRequest npsReportRequest)
        {
            if (npsReportRequest == null) { return null; }
            var isCompanyExist = SetCompanyIds(npsReportRequest);
            if (isCompanyExist)
            {
                var response = new NpsReportResponse();
                var endOffSet = GetEndOffset(npsReportRequest.StartOffset, npsReportRequest.PageSize);
                _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var reportRequest = Mapper.Map<NpsReportRequest, NpsFeedbackCampaignReportRequest>(npsReportRequest);
                var npsResponsesData = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetNpsResponsesReportData(reportRequest, endOffSet, FeedbackCampaignCode.NPS);
                if (npsResponsesData.HasData())
                {
                    response.TotalRows = npsResponsesData.Tables[0].Rows[0].Field<int>("TotalRows");
                    foreach (DataRow dataRow in npsResponsesData.Tables[0].Rows)
                    {
                        var npsResponsesReportData = new NpsResponsesReportData
                        {
                            Id = dataRow.Field<long>("Id"),
                            UserId = dataRow.Field<int>("UserId"),
                            CampaignDate = CultureHelper.GetShortDateTime(UiCultureCode, dataRow.Field<DateTime>("CampaignDate")),
                            CompanyName = dataRow.Field<string>("CompanyName"),
                            UserName = dataRow.Field<string>("FullName"),
                            Score = dataRow.Field<short>("Score"),
                            Comment = dataRow.Field<string>("Comment"),
                            Contact = dataRow.Field<bool>("AllowContactToUser") ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.No, UiCultureCode),
                            Remarks = dataRow.Field<string>("Remarks"),
                            UsageType = dataRow.Field<string>("UsageType"),
                            UserType = dataRow.Field<string>("UserType")
                        };
                        response.NpsResponseDetails.Add(npsResponsesReportData);
                    }
                    SetSurveyDrivers(response);
                    response.NpsResponseDetails.ToList().ForEach(x => SetUsageType(x));
                }
                return response;
            }
            return null;
        }

        /// <summary>
        /// Gets the NPS response user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns NPS user details
        /// </returns>
        public NpsUserMetadata GetNpsResponseUserDetails(int userId)
        {
            if (userId <= 0) { return null; }
            var response = new NpsUserMetadata();
            SetSolrEventLogCount(userId, response);
            response.UserName = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetUserName(userId);
            response.TotalLogOnCount = CultureHelper.FormatNumber(UiCultureCode, GetUserTotalLogOnCount(userId));
            response.FirstLogOnDate = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetUserFirstLogOnDate(userId);
            response.PreviousNpsScores.AddRange(GetUserPreviousNpsScores(userId));
            return response;
        }

        /// <summary>
        /// Sets the survey drivers.
        /// </summary>
        /// <param name="response">The response.</param>
        private void SetSurveyDrivers(NpsReportResponse response)
        {
            var npsFeedbackCampaignDrivers = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(response.NpsResponseDetails.Select(x => x.Id).ToList());
            if (npsFeedbackCampaignDrivers.HasItem())
            {
                foreach (var item in response.NpsResponseDetails)
                {
                    var npsFeedbackCampaignDriver = npsFeedbackCampaignDrivers.Where(x => x.NpsFeedbackCampaignId == item.Id).Select(x => new NpsFeedbackCampaignDriverMetadata { Code = x.Code, Remarks = x.Remarks }).ToList();
                    if (npsFeedbackCampaignDriver.HasItem())
                    {
                        item.SurveyDrivers = GetDrivers(npsFeedbackCampaignDriver, item.UsageType, item.Score);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the user previous NPS scores.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of previous NPS scores
        /// </returns>
        private ICollection<NpsReportChartData> GetUserPreviousNpsScores(int userId)
        {
            var npsFeedbackCampaigns = new List<NpsReportChartData>();
            var npsFeedbackCampaignInfo = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetNpsFeedbackCampaignByUserId(userId);
            if (npsFeedbackCampaignInfo.HasItem())
            {
                npsFeedbackCampaigns = npsFeedbackCampaignInfo.Select(x => new NpsReportChartData { CampaignDate = x.CampaignDate, Score = (short)x.Score }).ToList();
            }
            return npsFeedbackCampaigns;
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if any company exist; otherwise false.
        /// </returns>
        private bool SetCompanyIds(NpsReportRequest request)
        {
            var isCompanyExist = false;
            if (!request.CompanyIds.HasItem())
            {
                if (request.CustomerSegmentIds.HasItem())
                {
                    var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentIds(request.CustomerSegmentIds);
                    if (companiesUniqueIds.HasItem())
                    {
                        request.CompanyIds.AddRange(companiesUniqueIds);
                        isCompanyExist = true;
                    }
                }
                else if (request.CustomerSegmentUnitIds.HasItem())
                {
                    var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentUnitIds(request.CustomerSegmentUnitIds);
                    if (companiesUniqueIds.HasItem())
                    {
                        request.CompanyIds.AddRange(companiesUniqueIds);
                        isCompanyExist = true;
                    }
                }
                else
                {
                    isCompanyExist = true;
                }
            }
            else
            {
                isCompanyExist = true;
            }
            return isCompanyExist;
        }

        /// <summary>
        /// Sets the NPS monthly statics.
        /// </summary>
        /// <param name="npsMonthlyDataStatics">The NPS monthly data statics.</param>
        /// <returns>
        /// Returns NPS monthly report data
        /// </returns>
        private NpsMonthlyReportData SetNpsMonthlyStatics(DataRow npsMonthlyDataStatics)
        {
            var monthNumber = Convert.ToInt16(npsMonthlyDataStatics["CampaignMonth"], CultureInfo.InvariantCulture);
            var monthList = CultureHelper.GetMonthNames(UiCultureCode, new List<short> { monthNumber });
            var monthName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(monthList[monthNumber]);
            var npsMonthlyDataResponses = Convert.ToInt32(npsMonthlyDataStatics["Responses"], CultureInfo.InvariantCulture);
            var npsMonthlyDataPromoters = Convert.ToInt32(npsMonthlyDataStatics["Promoters"], CultureInfo.InvariantCulture);
            var npsMonthlyDataDetractors = Convert.ToInt32(npsMonthlyDataStatics["Detractors"], CultureInfo.InvariantCulture);
            var npsMonthlyReportData = new NpsMonthlyReportData
            {
                Month = monthName,
                Impressions = CultureHelper.FormatNumber(UiCultureCode, Convert.ToInt32(npsMonthlyDataStatics["Impressions"], CultureInfo.InvariantCulture)),
                Responses = CultureHelper.FormatNumber(UiCultureCode, npsMonthlyDataResponses),
                Promoters = CultureHelper.FormatNumber(UiCultureCode, npsMonthlyDataPromoters),
                Passives = CultureHelper.FormatNumber(UiCultureCode, Convert.ToInt16(npsMonthlyDataStatics["Passives"], CultureInfo.InvariantCulture)),
                Detractors = CultureHelper.FormatNumber(UiCultureCode, npsMonthlyDataDetractors)
            };
            double detractor = 0;
            double promoter = 0;
            if (npsMonthlyDataDetractors > 0)
            {
                detractor = (double)npsMonthlyDataDetractors * 100 / npsMonthlyDataResponses;
            }
            if (npsMonthlyDataPromoters > 0)
            {
                promoter = (double)npsMonthlyDataPromoters * 100 / npsMonthlyDataResponses;
            }
            npsMonthlyReportData.Score = CultureHelper.FormatNumber(UiCultureCode, (short)Math.Round(promoter - detractor));
            return npsMonthlyReportData;
        }

        /// <summary>
        /// Sets the NPS monthly data.
        /// </summary>
        /// <param name="npsMonthlyData">The NPS monthly data.</param>
        /// <param name="npsMonthlyReportData">The NPS monthly report data.</param>
        private void SetNpsMonthlyData(DataRow npsMonthlyData, NpsMonthlyReportData npsMonthlyReportData)
        {
            if (string.IsNullOrWhiteSpace(npsMonthlyReportData.Month))
            {
                var monthNumber = Convert.ToInt16(npsMonthlyData["CampaignMonth"], CultureInfo.InvariantCulture);
                var monthList = CultureHelper.GetMonthNames(UiCultureCode, new List<short> { monthNumber });
                npsMonthlyReportData.Month = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(monthList[monthNumber]);
            }
            npsMonthlyReportData.FirstUsers = CultureHelper.FormatNumber(UiCultureCode, Convert.ToInt16(npsMonthlyData["FirstUsersCount"], CultureInfo.InvariantCulture));
            npsMonthlyReportData.IntermediateUsers = CultureHelper.FormatNumber(UiCultureCode, Convert.ToInt16(npsMonthlyData["IntermediateUsersCount"], CultureInfo.InvariantCulture));
            npsMonthlyReportData.MatureUsers = CultureHelper.FormatNumber(UiCultureCode, Convert.ToInt16(npsMonthlyData["MatureUsersCount"], CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Sets the null data for NPS campaign.
        /// </summary>
        /// <param name="npsMonthlyReportData">The NPS monthly report data.</param>
        private static void SetNullDataForNpsCampaign(NpsMonthlyReportData npsMonthlyReportData)
        {
            npsMonthlyReportData.FirstUsers = "0";
            npsMonthlyReportData.IntermediateUsers = "0";
            npsMonthlyReportData.MatureUsers = "0";
        }

        /// <summary>
        /// Sets the null data for NPS campaign statistics.
        /// </summary>
        /// <param name="npsMonthlyReportData">The NPS monthly report data.</param>
        private static void SetNullDataForNpsCampaignStatistics(NpsMonthlyReportData npsMonthlyReportData)
        {
            npsMonthlyReportData.Score = "0";
            npsMonthlyReportData.Impressions = "0";
            npsMonthlyReportData.Responses = "0";
            npsMonthlyReportData.Promoters = "0";
            npsMonthlyReportData.Passives = "0";
            npsMonthlyReportData.Detractors = "0";
        }

        /// <summary>
        /// Sets the solr event log count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="npsUserMetadata">The NPS user meta data.</param>
        private void SetSolrEventLogCount(int userId, NpsUserMetadata npsUserMetadata)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var eventIds = new List<string>
            {
                EventType.AlertCreated.ToString(CultureInfo.InvariantCulture),
                EventType.DossierCreated.ToString(CultureInfo.InvariantCulture),
                EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture),
                EventType.SearchData.ToString(CultureInfo.InvariantCulture)
            };
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)))
            {
                Rows = 0,
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, eventIds) { Operator = QueryOperator.Or },
                },
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrJsonFacet(AppUsageIndex.EventId, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.EventId)
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            }
                        }
                    }
                }
            };
            SetSolrShards(queryBuilder, userId);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.JsonFacet != null && result.JsonFacet.Facets.Count > 0 && result.JsonFacet.Facets.ContainsKey(AppUsageIndex.EventId))
            {
                ProcessForTotalCount(result.JsonFacet.Facets, npsUserMetadata);
            }
        }

        /// <summary>
        /// Processes for total count.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="npsUserMetadata">The NPS user meta data.</param>
        private void ProcessForTotalCount(Dictionary<string, JsonFacet> facetPivots, NpsUserMetadata npsUserMetadata)
        {
            if (facetPivots != null && facetPivots.Count > 0 && facetPivots[AppUsageIndex.EventId].Buckets != null && facetPivots[AppUsageIndex.EventId].Buckets.Count > 0)
            {
                foreach (var facetItem in facetPivots[AppUsageIndex.EventId].Buckets)
                {
                    if (string.Equals(facetItem.Value, EventType.SearchData.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                    {
                        npsUserMetadata.TotalSearches = CultureHelper.FormatNumber(UiCultureCode, facetItem.Count);
                    }
                    else if (string.Equals(facetItem.Value, EventType.AlertCreated.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                    {
                        npsUserMetadata.TotalAlertsCreated = CultureHelper.FormatNumber(UiCultureCode, facetItem.Count);
                    }
                    else if (string.Equals(facetItem.Value, EventType.DossierCreated.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                    {
                        npsUserMetadata.TotalDossiersCreated = CultureHelper.FormatNumber(UiCultureCode, facetItem.Count);
                    }
                    else if (string.Equals(facetItem.Value, EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                    {
                        npsUserMetadata.TotalDocumentClicks = CultureHelper.FormatNumber(UiCultureCode, facetItem.Count);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int userId)
        {
            var userRoles = _npsFeedbackCampaignUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
            if (userRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                var shards = SolrUrlProvider.GetLoggingIndexShards(SubSiteCode);
                if (shards.Count > 0)
                {
                    queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.Combine, shards);
                }
            }
        }

        /// <summary>
        /// Gets the user total log on count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user total log on count.
        /// </returns>
        private int GetUserTotalLogOnCount(int userId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSecurityLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var eventIds = new List<string>
            {
                EventType.LogOnSuccess.ToString(CultureInfo.InvariantCulture),
                EventType.SsoSuccessLogOn.ToString(CultureInfo.InvariantCulture)
            };
            var query = new List<ISolrQuery> { new SolrFieldQuery(SecurityLogIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(SecurityLogIndex.EventId, eventIds) { Operator = QueryOperator.Or } };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(query, QueryOperator.And))
            {
                Rows = 0
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.NumberFound;
        }

        /// <summary>
        /// Gets the end offset.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns end offset
        /// </returns>
        private static int GetEndOffset(int startOffset, int pageSize)
        {
            return startOffset != 0 ? pageSize + startOffset - 1 : pageSize + startOffset;
        }

        /// <summary>
        /// Sets the drivers.
        /// </summary>
        /// <param name="driverDetails">The driver details.</param>
        /// <param name="usageType">Type of the usage.</param>
        /// <param name="score">The score.</param>
        private string GetDrivers(ICollection<NpsFeedbackCampaignDriverMetadata> driverDetails, string usageType, int score)
        {
            var driverInfo = new StringBuilder();
            if (driverDetails.HasItem())
            {
                var feedbackDriverMetadata = new Dictionary<string, ICollection<NpsFeedbackCampaignDriverMetadata>>();
                if (string.Equals(usageType, NpsUsageType.First, StringComparison.OrdinalIgnoreCase))
                {
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Activation, string.Empty);
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Help, string.Empty);
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.ProductExperience, string.Empty);
                }
                else
                {
                    var driverRoot = score == 9 || score == 10 ? NpsFeedbackCampaignDriverPrefix.PromoterRoot + "_" : NpsFeedbackCampaignDriverPrefix.DetractorRoot + "_";
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.OverallExperience, driverRoot);
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Content, driverRoot);
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Product, driverRoot);
                    SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Support, driverRoot);
                }
                foreach (var driver in feedbackDriverMetadata)
                {
                    AddDriverDetails(driverInfo, driver);
                }
            }
            return driverInfo.ToString();
        }

        /// <summary>
        /// Sets the driver details.
        /// </summary>
        /// <param name="driverDetails">The driver details.</param>
        /// <param name="feedbackDriverMetadata">The feedback driver meta data.</param>
        /// <param name="code">The code.</param>
        /// <param name="driverRoot">The driver root.</param>
        private static void SetDriverDetails(ICollection<NpsFeedbackCampaignDriverMetadata> driverDetails, Dictionary<string, ICollection<NpsFeedbackCampaignDriverMetadata>> feedbackDriverMetadata, string code, string driverRoot)
        {
            if (driverDetails.Any(x => x.Code.Contains(code)))
            {
                var subOptionsCode = !string.IsNullOrWhiteSpace(driverRoot) ? driverRoot + code : code;
                var driverData = driverDetails.Where(x => x.Code.StartsWith(subOptionsCode + "_", StringComparison.OrdinalIgnoreCase)).Select(x => new NpsFeedbackCampaignDriverMetadata
                {
                    Code = x.Code,
                    Remarks = x.Remarks
                }).ToList();
                feedbackDriverMetadata.Add(code, driverData);
            }
        }

        /// <summary>
        /// Adds the driver details.
        /// </summary>
        /// <param name="driverData">The driver data.</param>
        /// <param name="driver">The driver.</param>
        private void AddDriverDetails(StringBuilder driverData, KeyValuePair<string, ICollection<NpsFeedbackCampaignDriverMetadata>> driver)
        {
            var description = new StringBuilder();
            var resourceKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, driver.Key);
            var driverDisplayText = TextResourceManager.GetResource(resourceKey, UiCultureCode);
            if (driver.Value.HasItem())
            {
                foreach (var subOptions in driver.Value)
                {
                    var subOptionKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, subOptions.Code);
                    var subOptionDisplayText = !string.IsNullOrWhiteSpace(subOptions.Remarks) ? string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", driverDisplayText, TextResourceManager.GetResource(subOptionKey, UiCultureCode), subOptions.Remarks) : string.Format(CultureInfo.InvariantCulture, "{0}.{1}", driverDisplayText, TextResourceManager.GetResource(subOptionKey, UiCultureCode));
                    description.AppendLine(subOptionDisplayText);
                }
            }
            else
            {
                description.AppendLine(driverDisplayText);
            }
            driverData.Append(description);
        }

        /// <summary>
        /// Sets the type of the usage.
        /// </summary>
        /// <param name="npsResponsesReportData">The NPS responses report data.</param>
        private void SetUsageType(NpsResponsesReportData npsResponsesReportData)
        {
            switch (npsResponsesReportData.UsageType)
            {
                case NpsUsageType.First:
                    npsResponsesReportData.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, UiCultureCode);
                    break;
                case NpsUsageType.Intermediate:
                    npsResponsesReportData.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, UiCultureCode);
                    break;
                case NpsUsageType.Mature:
                    npsResponsesReportData.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, UiCultureCode);
                    break;
            }
        }

        #endregion
    }
}
