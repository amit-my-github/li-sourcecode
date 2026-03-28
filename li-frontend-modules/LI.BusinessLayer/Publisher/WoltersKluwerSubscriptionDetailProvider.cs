using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Publisher.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Wolters kluwer subscription detail provider class
    /// </summary>
    public class WoltersKluwerSubscriptionDetailProvider : BusinessBase, ISubscriptionDetailProvider
    {
        #region Member variables

        /// <summary>
        /// The publisher code mapping provider
        /// </summary>
        private readonly IPublisherCodeMappingProvider _publisherCodeMappingProvider;

        /// <summary>
        /// The subscription service invoker
        /// </summary>
        private readonly ISubscriptionClient _subscriptionClient;

        /// <summary>
        /// The reader writer locker
        /// </summary>
        private static readonly ReaderWriterLockSlim ReaderWriterLocker = new ReaderWriterLockSlim();

        /// <summary>
        /// The company sso repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerSubscriptionDetailProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        /// <param name="publisherCodeMappingProvider">The publisher code mapping provider.</param>
        /// <param name="subscriptionClient">The subscription client.</param>
        public WoltersKluwerSubscriptionDetailProvider(string subSiteCode, ICompanySsoRepository companySsoRepository, IPublisherCodeMappingProvider publisherCodeMappingProvider, ISubscriptionClient subscriptionClient)
        {
            _publisherCodeMappingProvider = publisherCodeMappingProvider;
            _companySsoRepository = companySsoRepository;
            _subscriptionClient = subscriptionClient;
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
            _publisherCodeMappingProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherCodeMappingProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the subscription details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Subscription information
        /// </returns>
        public ICollection<SsoSubscriptionDetails> Provide(int companyId, long ssoId)
        {
            ICollection<SsoSubscriptionDetails> subscriptionDetails = null;
            _companySsoRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (companyId > 0 && ssoId > 0)
            {
                var customerId = _companySsoRepository.GetSessionRequestVariable(companyId, ssoId);
                if (!string.IsNullOrWhiteSpace(customerId))
                {
                    subscriptionDetails = GetSubscriptionInformation(companyId, customerId);
                }
            }
            return subscriptionDetails;
        }

        /// <summary>
        /// Gets the wolters kluwer subscription details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Returns Subscription information
        /// </returns>
        public SubscriptionInformation Provide(int companyId, string customerId)
        {
            return GetSubscriptions(customerId);
        }

        /// <summary>
        /// Gets the subscriptions.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>Get subscription detail</returns>
        private SubscriptionInformation GetSubscriptions(string customerId)
        {
            var subscriptionInfo = new SubscriptionInformation();
            var userSubscription = _subscriptionClient.GetSubscription(customerId);
            if (userSubscription != null && userSubscription.Resources.Count > 0)
            {
                var subscriptionCodes = ProcessSubscriptionCodes(userSubscription.Resources);
                if (subscriptionCodes.HasItem())
                {
                    subscriptionInfo.SubscriptionCodes = GetSubscriptionCodeDetail(subscriptionCodes);
                }
            }
            return subscriptionInfo;
        }

        /// <summary>
        /// Processes the subscription codes.
        /// </summary>
        /// <param name="subscriptionsDetail">The subscriptions detail.</param>
        /// <returns>Return user subscription codes</returns>
        private static ICollection<string> ProcessSubscriptionCodes(ICollection<SubscriptionDetail> subscriptionsDetail)
        {
            var data = new List<string>();
            if (subscriptionsDetail != null && subscriptionsDetail.Count > 0)
            {
                foreach (var subscription in subscriptionsDetail.Where(x => x.SubscriptionCodes.Count > 0))
                {
                    data.AddRange(subscription.SubscriptionCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Substring(x.LastIndexOf(":", StringComparison.Ordinal) + 1)));
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the subscription code detail.
        /// </summary>
        /// <param name="licenseCodes">The license codes.</param>
        /// <returns>Return subscription code details</returns>
        private ICollection<SubscriptionCode> GetSubscriptionCodeDetail(ICollection<string> licenseCodes)
        {
            var subscriptionCodes = new List<SubscriptionCode>();
            var publisherCodes = _publisherCodeMappingProvider.GetAllPublisherCodeMapping();
            if (publisherCodes != null && publisherCodes.Count > 0)
            {
                Parallel.ForEach(licenseCodes, code =>
                {
                    var subscriptionCode = GetSubscriptionCode(code, publisherCodes);
                    ReaderWriterLocker.EnterWriteLock();
                    try
                    {
                        subscriptionCodes.Add(subscriptionCode);
                    }
                    finally
                    {
                        ReaderWriterLocker.ExitWriteLock();
                    }
                });
                return subscriptionCodes.OrderBy(x => x.Code).ToList();
            }
            return subscriptionCodes;
        }

        /// <summary>
        /// Gets the subscription information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Returns Subscription information
        /// </returns>
        private ICollection<SsoSubscriptionDetails> GetSubscriptionInformation(int companyId, string customerId)
        {
            var subscriptionDetails = new List<SsoSubscriptionDetails>();
            var subscriptionData = Provide(companyId, customerId);
            if (subscriptionData?.SubscriptionCodes != null)
            {
                foreach (var data in subscriptionData.SubscriptionCodes)
                {
                    var subscriptionDetail = new SsoSubscriptionDetails { Code = data.Code };
                    if (data.Titles.HasItem())
                    {
                        foreach (var ssoSubscription in data.Titles.Where(ssoSubscription => !string.IsNullOrWhiteSpace(ssoSubscription.Name)))
                        {
                            subscriptionDetail.DisplayCode = ssoSubscription.DisplayCode;
                            subscriptionDetail.Name = ssoSubscription.Name;
                        }
                    }
                    subscriptionDetails.Add(subscriptionDetail);
                }
            }
            return subscriptionDetails;
        }

        /// <summary>
        /// Gets the subscription code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="mapping">The mapping.</param>
        /// <returns></returns>
        private static SubscriptionCode GetSubscriptionCode(string code, IDictionary<string, ICollection<PublicationTitleDTO>> mapping)
        {
            var subscriptionCode = new SubscriptionCode { Code = code };
            if (mapping?.Count > 0 && mapping.ContainsKey(code) && mapping[code].HasItem())
            {
                subscriptionCode.Titles = mapping[code].Select(x => new SubscriptionTitle { Id = x.ID, Name = x.Name, DisplayCode = x.Displaycode, AccessCodeId = x.AccessCodeID }).ToList();
            }
            return subscriptionCode;
        }

        #endregion

    }
}