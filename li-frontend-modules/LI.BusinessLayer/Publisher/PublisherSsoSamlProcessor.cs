using AutoMapper;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Entity;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso saml processor class
    /// </summary>
    public class PublisherSsoSamlProcessor : BusinessBase, IPublisherSsoSamlProcessor
    {
        #region Member variables

        /// <summary>
        /// The sso saml data repository
        /// </summary>
        private readonly ISsoSamlDataRepository _ssoSamlDataRepository;

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoSamlProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="ssoSamlDataRepository">The sso saml data repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        public PublisherSsoSamlProcessor(string subSiteCode, ISsoSamlDataRepository ssoSamlDataRepository, ICompanySsoSamlDataRepository companySsoSamlDataRepository)
        {
            _ssoSamlDataRepository = ssoSamlDataRepository;
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            _ssoSamlDataRepository.Delete(ssoId);

        }

        /// <summary>
        /// Adds the publisher sso smal data.
        /// </summary>
        /// <param name="ssoSamlDataList">The sso saml datas.</param>
        public void Save(ICollection<SsoSamlData> ssoSamlDataList)
        {
            if (ssoSamlDataList != null && ssoSamlDataList.Count > 0)
            {
                var samlData = Mapper.Map<ICollection<SsoSamlData>, ICollection<SSOSAMLData>>(ssoSamlDataList);
                _ssoSamlDataRepository.Add(samlData);
            }
        }

        /// <summary>
        /// Gets the affected companies list.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public ICollection<string> GetAffectedCompaniesList(long ssoId)
        {
            ICollection<string> companies = null;
            if (ssoId > 0)
            {
                companies = _companySsoSamlDataRepository.GetAffectedCompaniesList(ssoId);
            }
            return companies;
        }

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml by ssoid
        /// </returns>
        public ICollection<SSOSAMLData> GetSsoSamlBySsoId(long ssoId)
        {
            ICollection<SSOSAMLData> ssoSmalList = null;
            if (ssoId > 0)
            {
                ssoSmalList = _ssoSamlDataRepository.GetSsoSamlBySsoId(ssoId);

            }
            return ssoSmalList;
        }

        #endregion

    }
}
