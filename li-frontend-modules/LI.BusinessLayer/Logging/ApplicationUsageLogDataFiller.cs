using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using System;
using System.Linq;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Application usage log data filler class
    /// </summary>
    public class ApplicationUsageLogDataFiller : BusinessBase, IApplicationUsageLogDataFiller
    {
        #region Member variables

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The event cache
        /// </summary>
        private readonly IEventCache _eventCache;

        /// <summary>
        /// The source data filler
        /// </summary>
        private readonly ISourceDataFiller _sourceDataFiller;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The customer segment repository
        /// </summary>
        private readonly ICustomerSegmentRepository _customerSegmentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogDataFiller" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="eventCache">The event cache.</param>
        /// <param name="sourceDataFiller">The source data filler.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="customerSegmentRepository">The customer segment repository.</param>
        public ApplicationUsageLogDataFiller(string subSiteCode, ISubSiteInformation subSiteInformation, IEventCache eventCache, ISourceDataFiller sourceDataFiller, IAppUserRepository appUserRepository, ICustomerSegmentRepository customerSegmentRepository)
        {
            _subSiteInformation = subSiteInformation;
            _eventCache = eventCache;
            _sourceDataFiller = sourceDataFiller;
            _appUserRepository = appUserRepository;
            _customerSegmentRepository = customerSegmentRepository;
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
            _sourceDataFiller.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceDataFiller.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void FillData(ApplicationUsageLog logData)
        {
            if (logData != null)
            {
                if (logData.Timestamp == DateTime.MinValue)
                {
                    logData.Timestamp = DateTime.Now;
                }
                FillSubSiteId(logData);
                FillApplicationData(logData);
                FillUserData(logData);
                FillPublisherData(logData);
                FillCustomerSegmentDetail(logData);
            }
        }

        /// <summary>
        /// Fills the publisher data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void FillPublisherData(ApplicationUsageLog logData)
        {
            if (!string.IsNullOrWhiteSpace(logData.DocumentSource))
            {
                _sourceDataFiller.FillData(logData);
            }
        }

        /// <summary>
        /// Fills the user data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void FillUserData(ApplicationUsageLog logData)
        {
            if (logData.UserId.HasValue && logData.UserId.Value > 0 && (!(logData.CompanyId.HasValue && logData.CompanyId.Value > 0) || !logData.IsUserDataSet))
            {
                var user = _appUserRepository.GetBasicInformation(logData.UserId.Value);
                if (user != null)
                {
                    logData.CompanyId = user.CompID;
                    logData.Department = user.Department;
                    logData.FunctionArea = user.FunctionArea;
                    logData.UserEmailAddress = user.Email;
                }
            }
            else if (logData.UserId.HasValue && logData.UserId.Value > 0)
            {
                var user = _appUserRepository.GetBasicInformation(logData.UserId.Value);
                if (user != null)
                {
                    logData.UserEmailAddress = user.Email;
                }
            }
        }

        /// <summary>
        /// Fills the application data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void FillApplicationData(ApplicationUsageLog logData)
        {
            if (!logData.EventId.HasValue) return;
            var events = _eventCache.GetCache();
            var eventData = events?.FirstOrDefault(x => x.EventID == logData.EventId.Value);
            if (eventData != null)
            {
                logData.ApplicationId = eventData.AppID;
            }
        }

        /// <summary>
        /// Fills the sub site identifier.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void FillSubSiteId(ApplicationUsageLog logData)
        {
            if ((logData.SubSiteId.HasValue && logData.SubSiteId.Value > 0) || logData.PreventSubSiteLogging) return;
            var subSite = _subSiteInformation.GetDefaultSite();
            if (subSite != null)
            {
                logData.SubSiteId = subSite.ID;
            }
        }

        /// <summary>
        /// Fills the customer segment detail.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void FillCustomerSegmentDetail(ApplicationUsageLog logData)
        {
            if (logData.CompanyId.HasValue && logData.CompanyId.Value > 0 && string.IsNullOrWhiteSpace(logData.CustomerSegment))
            {
                var customerSegment = _customerSegmentRepository.GetCustomerSegmentOfCompany(logData.CompanyId.Value);
                if (customerSegment != null)
                {
                    logData.CustomerSegment = customerSegment.Name;
                    logData.CustomerSegmentUnit = customerSegment.CustomerSegmentUnitName;
                }
            }
        }

        #endregion
    }
}
