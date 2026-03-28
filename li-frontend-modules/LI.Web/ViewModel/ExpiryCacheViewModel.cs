using LI.Core.Common.RegularExpressions;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Expiry Cache View Model Class
    /// </summary>
    public class ExpiryCacheViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the Company Id
        /// </summary>
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.ExpiryCacheInvalidCompanyId))]
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the User Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the custom cache
        /// </summary>
        public Dictionary<string, bool> CustomCache { get; set; }

        /// <summary>
        /// Gets or Sets the Page Type of View
        /// </summary>
        public ExpiryCachePageType PageType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is all company.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is all company; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllCompany { get; set; }

        #endregion
    }
}