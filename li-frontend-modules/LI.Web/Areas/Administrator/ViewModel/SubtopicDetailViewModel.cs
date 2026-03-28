using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Subtopic detail view model class
    /// </summary>
    public class SubtopicDetailViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(HelpCenterSubtopic.Title)]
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
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        [Range(1, HelpCenterTopic.Sorting, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "HelpCenterMaxSortingPriorityInvalidMessage")]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "HelpCenterMaxSortingPriorityInvalidMessage")]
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
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterTopicTitle))]
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [RegularExpression(UrlRegex.Url, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.UrlInvalidMessage))]
        [MaximumLength(HelpCenterSubtopic.Url)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Url))]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance allow in new tab.
        /// </summary>
        /// <value>
        ///  True if this instance is allow in new tab otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.OpenInNewTab))]
        public bool AllowInNewTab { get; set; }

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

        #endregion
    }
}