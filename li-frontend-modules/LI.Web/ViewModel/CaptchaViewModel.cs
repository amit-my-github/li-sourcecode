using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Captcha view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
    public class CaptchaViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the captcha code.
        /// </summary>
        /// <value>
        /// The captcha code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), Display(ResourceType = typeof(TextResources), Name = "CaptchaCode")]
        [Mandatory]
        public string CaptchaCode { get; set; }

        /// <summary>
        /// Gets or sets the page name.
        /// </summary>
        /// <value>
        /// The page name.
        /// </value>
        public string Page { get; set; }

        #endregion	
    }
}