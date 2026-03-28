using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Language;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Help center topic detail view model
    /// </summary>
    public class HelpCenterTopicDetailViewModel
    {
        #region Constructor and Finalizer 

        /// <summary>
        /// Initializes a new instance of the <see cref="TextContentViewModel"/> class.
        /// </summary>
        public HelpCenterTopicDetailViewModel()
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
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(HelpCenterTopic.Title)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Description))]
        [AllowHtml]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the icon.
        /// </summary>
        /// <value>
        /// The icon.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterTopicIcon))]
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        [Range(1, HelpCenterTopic.Sorting, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.HelpCenterMaxSortingPriorityInvalidMessage))]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.HelpCenterMaxSortingPriorityInvalidMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterSortingPriority))]
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// True if this instance is enabled otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterPublished))]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the upload file.
        /// </summary>
        /// <value>
        /// The upload file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CultureCode))]
        public string CultureCode { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public ICollection<LanguageDetail> Languages { get;}

        #endregion
    }
}