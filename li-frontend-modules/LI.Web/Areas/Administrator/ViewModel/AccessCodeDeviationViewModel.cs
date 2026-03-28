using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User deviation access codes class
    /// </summary>
    [Serializable]
    public class AccessCodeDeviationViewModel
    {
        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets the deviation code.
        /// </summary>
        /// <value>
        /// The deviation code.
        /// </value>
        public CompanyAccessCodeViewModel DeviationCode { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }
    } 
}