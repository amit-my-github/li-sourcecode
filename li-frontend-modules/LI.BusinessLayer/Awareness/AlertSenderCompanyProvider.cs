using AutoMapper;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender company provider class
    /// </summary>
    public class AlertSenderCompanyProvider : BusinessBase, IAlertSenderCompanyProvider
    {
        #region Member variables
        
        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        #endregion

        #region Constructors & Finalizers


        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSenderCompanyProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        public AlertSenderCompanyProvider(string subSiteCode, ICompanySiteAccessRepository companySiteAccessRepository)
        {
            _companySiteAccessRepository = companySiteAccessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of company site access information based on company identifier.
        /// </returns>
        public ICollection<SubSiteInformation> GetCompanySiteAccessByCompanyId(int companyId)
        {
            return Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<SubSiteInformation>>(_companySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId));
        }

        #endregion
    }
}