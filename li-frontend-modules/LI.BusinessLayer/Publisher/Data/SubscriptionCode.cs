using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher.Data
{
    /// <summary>
    /// Subscription code class
    /// </summary>
    public class SubscriptionCode
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the titles.
        /// </summary>
        /// <value>
        /// The titles.
        /// </value>
        public ICollection<SubscriptionTitle> Titles { get; set; }
    }
}
