using LI.BusinessLayer.Publisher.Data;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Wolters kluwer subscription client class
    /// </summary>

    public class WoltersKluwerSubscriptionClient : BusinessBase, ISubscriptionClient
    {

        #region Member variables

        /// <summary>
        /// The subscription service invoker
        /// </summary>
        private readonly ISubscriptionReader _subscriptionReader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerSubscriptionClient"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subscriptionReader">The subscription reader.</param>
        public WoltersKluwerSubscriptionClient(string subSiteCode, ISubscriptionReader subscriptionReader)
        {
            _subscriptionReader = subscriptionReader;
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
            _subscriptionReader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _subscriptionReader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets user subscription.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Return user subscription
        /// </returns>
        public Subscription GetSubscription(string customerId)
        {
            return _subscriptionReader.GetSubscription(customerId);
        }

        #endregion
    }
}