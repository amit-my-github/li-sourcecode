using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Payment methods class
    /// </summary>
    public class PaymentMethod
    {
        #region Constructor and Finlizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentMethod"/> class.
        /// </summary>
        public PaymentMethod()
        {
            Providers = new List<ProviderInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the payment identifier.
        /// </summary>
        /// <value>
        /// The payment identifier.
        /// </value>
        public int PaymentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the method.
        /// </summary>
        /// <value>
        /// The name of the method.
        /// </value>
        public string MethodName { get; set; }

        /// <summary>
        /// Gets the providers.
        /// </summary>
        /// <value>
        /// The providers.
        /// </value>
        [JsonProperty("ProviderInformations")]
        public ICollection<ProviderInformation> Providers { get; private set; }

        #endregion
    }
}
