using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Payment service provider
    /// </summary>
    public class PaymentServiceProvider : BusinessBase, IPaymentServiceProvider
    {

        #region Member variables

        /// <summary>
        /// The intershop service client
        /// </summary>
        private readonly IIntershopServiceClient _intershopServiceClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentServiceProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="intershopServiceClient">The intershop service client.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public PaymentServiceProvider(string subSiteCode, IIntershopServiceClient intershopServiceClient)
        {
            _intershopServiceClient = intershopServiceClient;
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
            _intershopServiceClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _intershopServiceClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return payment service provider banks
        /// </returns>
        public ICollection<Bank> Provide(int userId)
        {
            var banks = new List<Bank>();
            if(userId > 0)
            {
                _intershopServiceClient.UserId = userId;
                var providers = _intershopServiceClient.GetBanks();
                if (providers != null && providers.Count > 0)
                {
                    banks.AddRange(providers);
                }
            }
            return banks;
        }

        #endregion

    }
}
