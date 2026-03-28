using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Entity;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher sso management class
    /// </summary>
    public class PublisherSsoManagement : BusinessBase, IPublisherSsoManagement
    {
        #region Member variables

        /// <summary>
        /// The company sso repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        public PublisherSsoManagement(string subSiteCode, ICompanySsoRepository companySsoRepository, ICompanySsoSamlDataRepository companySsoSamlDataRepository)
        {
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _companySsoRepository = companySsoRepository;
            SubSiteCode = subSiteCode;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Save publisher sso details.
        /// </summary>
        /// <param name="savePublisherSsoRequest">The save publisher sso request.</param>
        /// <returns>
        /// Returns status as success if data successfully inserted in db otherwise invalid.
        /// </returns>
        public string Save(SavePublisherSsoRequest savePublisherSsoRequest)
        {
            var response = ResponseStatus.Invalid;
            if (savePublisherSsoRequest == null)
            {
                return response;
            }
            _companySsoRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (savePublisherSsoRequest.CompanyId > 0)
            {
                if (savePublisherSsoRequest.SsoIdsToDelete != null && savePublisherSsoRequest.SsoIdsToDelete.Count > 0)
                {
                    _companySsoSamlDataRepository.Delete(savePublisherSsoRequest.CompanyId, savePublisherSsoRequest.SsoIdsToDelete);
                }
                _companySsoRepository.DeleteByCompanyId(savePublisherSsoRequest.CompanyId);

                if (!IsJwtGroupExist(savePublisherSsoRequest.PublisherSsoDetails))
                {
                    if (savePublisherSsoRequest.PublisherSsoDetails != null && savePublisherSsoRequest.PublisherSsoDetails.Count > 0)
                    {
                        var ssoDetails = Mapper.Map<ICollection<PublisherSso>, ICollection<CompanySSO>>(savePublisherSsoRequest.PublisherSsoDetails);
                        _companySsoRepository.Add(ssoDetails, savePublisherSsoRequest.CompanyId);
                    }
                    response = ResponseStatus.Success;
                }
                else
                {
                    response = ResponseStatus.AlreadyExist;
                }
            }
            return response;
        }

        /// <summary>
        /// Processes the JWT.
        /// </summary>
        /// <param name="publisherJwtSso">The publisher JWT sso.</param>
        private bool IsJwtGroupExist(ICollection<PublisherSso> publisherJwtSso)
        {
            var isJwtValueExists = false;
            if (publisherJwtSso.Any())
            {
                var tempSsoIds = _companySsoRepository.GetJwtSsoDetail(publisherJwtSso.Select(x => x.SsoId).ToList());
                if (tempSsoIds?.Count > 0)
                {
                    var currentJwtRequestGroupId = publisherJwtSso.Where(s => !string.IsNullOrWhiteSpace(s.SessionRequestVariable) && tempSsoIds.Contains(s.SsoId)).Select(s => s.SessionRequestVariable.Split(',')[0]).Distinct().ToList();
                    if (currentJwtRequestGroupId.Count > 0)
                    {
                        var existingJwtGroupIds = _companySsoRepository.GetSessionJwtRequestVariables().Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Split(',')[0]).Distinct().ToList();
                        if (existingJwtGroupIds.Count > 0)
                        {
                            var test = currentJwtRequestGroupId.Intersect(existingJwtGroupIds);
                            isJwtValueExists = test.Any();
                        }
                    }
                }
            }
            return isJwtValueExists;
        }

        #endregion
    }
}
