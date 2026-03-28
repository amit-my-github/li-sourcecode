using LI.Core.Database.Tables;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Share template view model class
    /// </summary>
    public class ShareTemplateViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ShareTemplateViewModel"/> class.
        /// </summary>
        public ShareTemplateViewModel()
        {
            SharingList = new List<TemplateSharingData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the template.
        /// </summary>
        /// <value>
        /// The name of the template.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(HomepageTemplate.TemplateName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HomepageTemplateTemplateName))]
        public string TemplateName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the sharing list.
        /// </summary>
        /// <value>
        /// The sharing list.
        /// </value>
        public ICollection<TemplateSharingData> SharingList { get; private set; }

        /// <summary>
        /// Gets or sets the home page template identifier.
        /// </summary>
        /// <value>
        /// The home page template identifier.
        /// </value>
        public int? HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show three columns on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show three columns on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowThreeColumnsOnPhp))]
        public bool IsShowThreeColumnsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        #endregion
    }
}