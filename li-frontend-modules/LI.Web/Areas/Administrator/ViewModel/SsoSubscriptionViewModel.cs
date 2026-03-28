using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Sso subscription view model class
    /// </summary>
    public class SsoSubscriptionViewModel
    {

        /// <summary>
        /// Gets or sets the sso subscription details.
        /// </summary>
        /// <value>
        /// The sso subscription details.
        /// </value>
        public ICollection<SsoSubscriptionDetails> SsoSubscriptionDetails { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }
        
    }
}