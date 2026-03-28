using System.Collections.Generic;
using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request
{

    /// <summary>
    /// Provider information
    /// </summary>
    public class ProviderInformation
    {

        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderInformation"/> class.
        /// </summary>
        public ProviderInformation()
        {
            PaymentProvider = new List<PaymentProvider>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the payment provider.
        /// </summary>
        /// <value>
        /// The payment provider.
        /// </value>
        [JsonProperty("results")]
        public ICollection<PaymentProvider> PaymentProvider { get; private set; } 

        #endregion
    }
}
