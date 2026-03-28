using AutoMapper;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using System;
using System.Globalization;
using System.Text;
using LibraryCredit = LI.Model.BusinessModel.Publisher.LibraryCredit;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Library credit management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCreditManagement" />
    public class LibraryCreditManagement : BusinessBase, ILibraryCreditManagement
    {
        #region Member variables

        /// <summary>
        /// The library credit repository
        /// </summary>
        private readonly ILibraryCreditRepository _libraryCreditRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers    

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCreditManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCreditRepository">The library credit repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public LibraryCreditManagement(string subSiteCode, ILibraryCreditRepository libraryCreditRepository, ICompanyRepository companyRepository, Logging.ILogger logger, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
        {
            _libraryCreditRepository = libraryCreditRepository;
            _companyRepository = companyRepository;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _appUserRepository = appUserRepository;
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
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string Add(LibraryCredit libraryCredit)
        {
            if (libraryCredit != null)
            {
                var libraryCreditData = Mapper.Map<LibraryCredit, LI.Data.Entity.LibraryCredit>(libraryCredit);
                _libraryCreditRepository.Add(libraryCreditData);
                LogAddLibraryCredit(libraryCredit);
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        public void ChangeStatus(LibraryCredit libraryCredit)
        {
            if (libraryCredit != null)
            {
                _libraryCreditRepository.ChangeStatus(libraryCredit.Id, libraryCredit.IsEnabled, libraryCredit.CompanyId);
                LogLibraryCreditStatus(libraryCredit);
            }
        }

        /// <summary>
        /// Logs the add library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        private void LogAddLibraryCredit(LibraryCredit libraryCredit)
        {
            var loggedInUserDetail = _appUserRepository.UserDetailsByUserId(libraryCredit.AddedBy);
            var changeString = new StringBuilder();
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.Add, UsageLoggingControlCharacters.Linefeed));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.Company, _companyRepository.GetCompanyNameById(libraryCredit.CompanyId)));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Publisher, libraryCredit.Publisher));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.StartDate, libraryCredit.StartDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture)));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.EndDate, libraryCredit.EndDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture)));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Amount, libraryCredit.Amount));
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.LibraryCredit,
                UserId = libraryCredit.AddedBy,
                ChangesMadeByUserId = libraryCredit.AddedBy,
                ChangesMade = changeString.ToString(),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                AdministratorName = loggedInUserDetail != null ? loggedInUserDetail.FullName : string.Empty,
                AdministratorCompanyName = loggedInUserDetail != null ? _companyRepository.GetCompanyNameById(loggedInUserDetail.CompID) : string.Empty,
                CustomerCompanyName = _companyRepository.GetCompanyNameById(libraryCredit.CompanyId),
                CustomerCompanyId = libraryCredit.CompanyId
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Logs the library credit status.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        private void LogLibraryCreditStatus(LibraryCredit libraryCredit)
        {
            var loggedInUserDetail = _appUserRepository.UserDetailsByUserId(libraryCredit.AddedBy);
            var changeString = new StringBuilder();
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.Update, UsageLoggingControlCharacters.Linefeed));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.Company, _companyRepository.GetCompanyNameById(libraryCredit.CompanyId)));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.CreditId, libraryCredit.Id));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Publisher, libraryCredit.Publisher));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Status, libraryCredit.IsEnabled ? LibraryCreditLoggingInfo.Active : LibraryCreditLoggingInfo.Inactive));
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.LibraryCredit,
                UserId = libraryCredit.AddedBy,
                ChangesMadeByUserId = libraryCredit.AddedBy,
                ChangesMade = changeString.ToString(),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                AdministratorName = loggedInUserDetail != null ? loggedInUserDetail.FullName : string.Empty,
                AdministratorCompanyName = loggedInUserDetail != null ? _companyRepository.GetCompanyNameById(loggedInUserDetail.CompID) : string.Empty,
                CustomerCompanyName = _companyRepository.GetCompanyNameById(libraryCredit.CompanyId),
                CustomerCompanyId = libraryCredit.CompanyId
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}
