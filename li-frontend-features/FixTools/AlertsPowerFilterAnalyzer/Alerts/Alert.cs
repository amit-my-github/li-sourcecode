using System.Collections.Generic;

namespace AlertsPowerFilterAnalyzer.Alerts
{
    /// <summary>
    /// Alert class
    /// </summary>
    public class Alert
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string AlertName { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public string CompanyName { get; set; }
        
        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public AlertSearchInformation SearchInfo { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether send alert email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if send alert email; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the filter queries item.
        /// </summary>
        /// <value>
        /// The filter queries item.
        /// </value>
        public List<string> FilterQueriesItem { get; set; }
    }
}