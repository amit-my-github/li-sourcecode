using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Payment options
    /// </summary>
    public class PaymentOptions
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentOptions"/> class.
        /// </summary>
        public PaymentOptions()
        {
            PaymentMethods = new List<PaymentMethod>();            
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the payment methods.
        /// </summary>
        /// <value>
        /// The payment methods.
        /// </value>
        [JsonProperty("value")]
        public ICollection<PaymentMethod> PaymentMethods { get; private set; }

        #endregion
    }
}
