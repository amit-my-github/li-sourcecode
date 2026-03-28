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
    /// Steps view model class.
    /// </summary>
    public class HelpCenterStepViewModel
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
        /// Gets or sets sub topic the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long SubtopicId { get; set; }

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
        /// Gets or sets the image.
        /// </summary>
        /// <value>
        /// The image.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] StepImage { get; set; }

        /// <summary>
        /// Gets or sets content type.
        /// </summary>
        /// <value>
        /// The content type.
        /// </value>
        public string StepImageContentType { get; set; }

        /// <summary>
        /// Gets or sets a sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        [Range(1, HelpCenterTopic.Sorting, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.HelpCenterMaxSortingPriorityInvalidMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterSortingPriority))]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.HelpCenterMaxSortingPriorityInvalidMessage))]
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the isEnabled.
        /// </summary>
        /// <value>
        /// The isEnabled.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterPublished))]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the upload file.
        /// </summary>
        /// <value>
        /// The upload file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterTopicTitle))]
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the subtopic title.
        /// </summary>
        /// <value>
        /// The subtopic title.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.HelpCenterSubtopicTitle))]
        public string SubtopicTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is save new.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is save new; otherwise, <c>false</c>.
        /// </value>
        public bool IsSaveNew { get; set; }

        #endregion
    }
}