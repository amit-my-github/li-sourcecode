using LI.BusinessLayer.Cache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso dependency remover class
    /// </summary>
    public class PublisherSsoDependencyRemover : BusinessBase, IPublisherSsoDependencyRemover
    {
        #region Member variables

        /// <summary>
        /// The publisher sso dependency remover unit of work
        /// </summary>
        private readonly IPublisherSsoDependencyRemoverUnitOfWork _publisherSsoDependencyRemoverUnitOfWork;

        /// <summary>
        /// The publisher sso cache
        /// </summary>
        private readonly IPublisherSsoCache _publisherSsoCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoDependencyRemover"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherSsoDependencyRemoverUnitOfWork">The _publisher sso dependency remover unit of work.</param>
        /// <param name="publisherSsoCache">The _publisher sso cache.</param>
        public PublisherSsoDependencyRemover(string subSiteCode, IPublisherSsoDependencyRemoverUnitOfWork publisherSsoDependencyRemoverUnitOfWork, IPublisherSsoCache publisherSsoCache)
        {
            _publisherSsoCache = publisherSsoCache;
            _publisherSsoDependencyRemoverUnitOfWork = publisherSsoDependencyRemoverUnitOfWork;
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
            _publisherSsoCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherSsoCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Removes the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void RemovePublisherSsoById(long ssoId)
        {
            if (ssoId <= 0) return;
            _publisherSsoDependencyRemoverUnitOfWork.CompanySsoRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _publisherSsoDependencyRemoverUnitOfWork.PublisherSsoUrlPrefixRepository.Delete(ssoId);
            _publisherSsoDependencyRemoverUnitOfWork.CompanySsoSamlDataRepository.Delete(ssoId);
            _publisherSsoDependencyRemoverUnitOfWork.CompanySsoRepository.Delete(ssoId);
            _publisherSsoDependencyRemoverUnitOfWork.SamlDataRepository.Delete(ssoId);
            _publisherSsoCache.Expire();
        }

        #endregion
    }
}
