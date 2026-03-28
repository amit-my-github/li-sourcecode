using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using MaximumLengthValue = LI.Core.Database.Tables.EmailPlaceholder;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// View model class for email placeholder.
    /// </summary>
    public class EmailPlaceholderViewModel
    {
        #region Constructor and Finalizer 

        /// <summary>
        /// Initializes a new instance of the <see cref="TextContentViewModel"/> class.
        /// </summary>
        public EmailPlaceholderViewModel()
        {
            Languages = new List<LanguageDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [AllowHtml]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Content))]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Description)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Description))]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Website))]
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public List<SubSiteInformation> SubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public ICollection<LanguageDetail> Languages { get; }

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CultureCode))]
        public string CultureCode { get; set; }

        #endregion

    }
}