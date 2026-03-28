using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Publisher;
using LI.Resources.Localization;
using System;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Customer subscription class
    /// </summary>
    public class CustomerSubscription : BusinessBase, ICustomerSubscription
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The publication title code repository
        /// </summary>
        private readonly IPublicationTitleCodeRepository _publicationTitleCodeRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerSubscription" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="publicationTitleCodeRepository">The publication title code repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        public CustomerSubscription(string subSiteCode, ICompanyRepository companyRepository, IAppUserRepository appUserRepository, IPublicationTitlesRepository publicationTitlesRepository, IPublicationTitleCodeRepository publicationTitleCodeRepository, ISubSiteInformation subSiteInformation, ILogger logger)
        {
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
            _publicationTitleCodeRepository = publicationTitleCodeRepository;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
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
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        public string IsAuthorized(int userId, string clientIpAddress)
        {
            var status = ResponseStatus.Success;
            if (userId > 0)
            {
                var companyId = _appUserRepository.GetCompanyId(userId);
                if (companyId.HasValue)
                {
                    var companyData = _companyRepository.GetCompanyData(companyId.Value);
                    if (companyData?.IsPublisher != null && companyData.IsPublisher.Value && companyData.PublisherID.HasValue && companyData.PublisherID.Value != -1)
                    {
                        if (companyData.IsAllowAccessToPublisherSubscriptionApi)
                        {
                            if (!string.IsNullOrWhiteSpace(companyData.WhitelistedIpAddressForPublisherSubscriptionApi))
                            {
                                var allowedIpAddresses = companyData.WhitelistedIpAddressForPublisherSubscriptionApi.Split(';');
                                if (!allowedIpAddresses.Contains(clientIpAddress))//if company has no ip address, user consider as authorized user.
                                {
                                    status = ResponseStatus.UnauthorizedIpAddress;
                                }
                            }
                        }
                        else
                        {
                            status = ResponseStatus.NoAccessOnPublicationSubscriptionInformation;
                        }
                    }
                    else
                    {
                        status = ResponseStatus.NoAccessOnPublicationSubscriptionInformation;
                    }
                }
                else
                {
                    status = ResponseStatus.NoAccessOnPublicationSubscriptionInformation;
                }
            }
            else
            {
                status = ResponseStatus.NoAccessOnPublicationSubscriptionInformation;
            }
            return status;
        }

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns customers.
        /// </returns>
        public CustomerSubscriptionResponse GetCustomers(int userId)
        {
            var count = 0;
            var customerSubscriptionResponse = new CustomerSubscriptionResponse();
            var companyId = _appUserRepository.GetCompanyId(userId);
            if (companyId.HasValue)
            {
                var companyData = _companyRepository.GetCompanyData(companyId.Value);
                if (companyData?.IsPublisher != null && companyData.IsPublisher.Value && companyData.PublisherID.HasValue && companyData.PublisherID.Value != -1)
                {
                    _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var customers = _companyRepository.GetCustomersByPublisherId(companyData.PublisherID.Value);
                    if (customers.HasData())
                    {
                        count = customers.Tables[0].Rows.Count;
                        customerSubscriptionResponse.Count = count;
                        foreach (DataRow customer in customers.Tables[0].Rows)
                        {
                            var pilotType = customer.Field<string>("PilotType");
                            var customerData = new Customer
                            {
                                Id = customer.Field<int>("CompId"),
                                Name = !string.IsNullOrWhiteSpace(pilotType) ? TextResourceManager.GetResource(TextResourceKeys.CompanyTypePilot, UiCultureCode) : customer.Field<string>("Name")
                            };
                            customerSubscriptionResponse.Customers.Add(customerData);
                        }
                    }
                }
            }
            Log(null, userId, count, LoggingSearchType.PublisherSubscriptionApiGetCustomers);
            return customerSubscriptionResponse;
        }

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publication titles.
        /// </returns>
        public PublicationSubscriptionResponse GetPublicationTitlesByCompanyId(int userId, int companyId)
        {
            var count = 0;
            var publicationSubscriptionResponse = new PublicationSubscriptionResponse();
            var userCompanyId = _appUserRepository.GetCompanyId(userId);
            if (userCompanyId.HasValue)
            {
                var companyData = _companyRepository.GetCompanyData(userCompanyId.Value);
                if (companyData?.IsPublisher != null && companyData.IsPublisher.Value && companyData.PublisherID.HasValue && companyData.PublisherID.Value != -1)
                {
                    _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var publicationTitles = _publicationTitlesRepository.GetPublicationTitlesByCompanyId(companyId, companyData.PublisherID.Value);
                    if (publicationTitles.HasData())
                    {
                        var requestedCompanyData = _companyRepository.GetCompanyData(companyId);
                        _publicationTitleCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var publicationTitleCodes = _publicationTitleCodeRepository.GetPublicationTitleCodesByCompanyId(companyId, companyData.PublisherID.Value);
                        var companyName = string.Empty;
                        if (requestedCompanyData != null)
                        {
                            companyName = !string.IsNullOrWhiteSpace(requestedCompanyData.PilotType) ? TextResourceManager.GetResource(TextResourceKeys.CompanyTypePilot, UiCultureCode) : requestedCompanyData.Name;
                        }
                        count = publicationTitles.Tables[0].Rows.Count;
                        publicationSubscriptionResponse.Count = count;
                        publicationSubscriptionResponse.CompanyName = companyName;
                        foreach (DataRow publicationTitle in publicationTitles.Tables[0].Rows)
                        {
                            var publicationTitleData = new PublicationTitle
                            {
                                Name = publicationTitle.Field<string>("Name"),
                                Code = publicationTitle.Field<string>("DisplayCode")
                            };
                            if (publicationTitleCodes.Tables[0].HasRow())
                            {
                                var publicationTitleCode = publicationTitleCodes.Tables[0].AsEnumerable().Where(x => x.Field<long>("PublicationTitleId") == publicationTitle.Field<int>("Id")).Select(row => row.Field<string>("ExternalCode")).ToList();
                                if (publicationTitleCode.HasItem())
                                {
                                    publicationTitleData.PublisherCodes.AddRange(publicationTitleCode);
                                }
                            }
                            publicationSubscriptionResponse.PublicationTitles.Add(publicationTitleData);
                        }
                    }
                }
            }
            Log(companyId, userId, count, LoggingSearchType.PublisherSubscriptionApiGetCustomerSubscriptions);
            return publicationSubscriptionResponse;
        }

        /// <summary>
        /// Logs the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="count">The count.</param>
        /// <param name="loggingSearchType">Type of the logging search.</param>
        private void Log(int? companyId, int userId, int count, long loggingSearchType)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.PublisherSubscriptionApiInvoked,
                SearchTypeId = (int?)loggingSearchType,
                ChangesMade = GetChangesMade(companyId, count),
                ChangesMadeByUserId = userId,
                UserId = userId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Gets the changes made.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="count">The count.</param>
        /// <returns>
        /// Returns change made string.
        /// </returns>
        private static string GetChangesMade(int? companyId, int count)
        {
            var addElement = new XElement("data");
            if (companyId.HasValue)
            {
                addElement.Add(new XElement("companyId", companyId.Value));
            }
            addElement.Add(new XElement("resultCount", count));
            return addElement.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}
