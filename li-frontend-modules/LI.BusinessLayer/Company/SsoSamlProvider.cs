using AutoMapper;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Sso saml data provider class
    /// </summary>
    public class SsoSamlProvider : BusinessBase, ISsoSamlProvider
    {
        #region Member variables

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        /// <summary>
        /// The sso saml data repository
        /// </summary>
        private readonly ISsoSamlDataRepository _ssoSamlDataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SsoSamlProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        /// <param name="ssoSamlDataRepository">The sso saml data repository.</param>
        public SsoSamlProvider(string subSiteCode, ICompanySsoSamlDataRepository companySsoSamlDataRepository, ISsoSamlDataRepository ssoSamlDataRepository)
        {
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _ssoSamlDataRepository = ssoSamlDataRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sso saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns company sso saml details
        /// </returns>
        public ICollection<CompanySsoSamlData> GetSsoSamlDetails(int companyId, long ssoId)
        {
            ICollection<CompanySsoSamlData> ssoSamlDetails = null;
            if (ssoId > 0 && companyId > 0)
            {
                ssoSamlDetails = Mapper.Map<ICollection<CompanySSOSAMLData>, ICollection<CompanySsoSamlData>>(_companySsoSamlDataRepository.GetSamlDetails(companyId, ssoId));
                if (ssoSamlDetails.Count == 0)
                {
                    ssoSamlDetails = Mapper.Map<ICollection<SSOSAMLData>, ICollection<CompanySsoSamlData>>(_ssoSamlDataRepository.GetSsoSamlBySsoId(ssoId));
                }
            }
            return ssoSamlDetails;
        }

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details by sso identifier
        /// </returns>
        public ICollection<SsoSamlData> GetSsoSamlBySsoId(long ssoId)
        {
            var ssoSamlDetails = new List<SsoSamlData>();
            if (ssoId > 0)
            {
                ssoSamlDetails.AddRange(Mapper.Map<ICollection<SSOSAMLData>, ICollection<SsoSamlData>>(_ssoSamlDataRepository.GetSsoSamlBySsoId(ssoId)));
            }
            return ssoSamlDetails;
        }

        #endregion

    }
}
