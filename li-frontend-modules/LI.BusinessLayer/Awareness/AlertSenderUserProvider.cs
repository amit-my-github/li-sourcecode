using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender user provider class
    /// </summary>
    public class AlertSenderUserProvider : BusinessBase, IAlertSenderUserProvider
    {
        #region Member variables
        
        /// <summary>
        /// The alert sender unit of work
        /// </summary>
        private readonly IAlertSenderUnitOfWork _alertSenderUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSenderUserProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertSenderUnitOfWork">The alert sender unit of work.</param>
        public AlertSenderUserProvider(string subSiteCode, IAlertSenderUnitOfWork alertSenderUnitOfWork)
        {
            _alertSenderUnitOfWork = alertSenderUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user details for alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        public AppUserDTO GetUserDetailsForAlert(int userId)
        {
            return _alertSenderUnitOfWork.AppUserRepository.GetUserDetail(userId);
        }

        /// <summary>
        /// Gets the user preference for combined email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns combined email preference
        /// </returns>
        public bool GetUserPreferenceForCombinedEmail(int userId)
        {
            return _alertSenderUnitOfWork.UserPreferencesRepository.GetUserPreferenceForCombinedEmail(userId);
        }

        /// <summary>
        /// Gets the awareness box users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns users
        /// </returns>
        public ICollection<int> GetUserIds(ICollection<int> userIds, ICollection<int> alertIds)
        {
            var users = new List<int>();
            var awarenessSentDetails = _alertSenderUnitOfWork.AwarenessSentRepository.GetUnsentAlerts(userIds, alertIds);
            if (awarenessSentDetails != null && awarenessSentDetails.Count > 0)
            {
                users.AddRange(awarenessSentDetails.Select(x => x.UserId).Distinct());
            }
            return users;
        }

        /// <summary>
        /// Determines whether company exist or not during alert processing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if company exists; otherwise false.
        /// </returns>
        public bool IsValidCompanyForAlertProcess(int userId)
        {
            return _alertSenderUnitOfWork.CompanyRepository.IsValidCompanyForAlertProcess(userId);
        }
        
        #endregion

    }
}