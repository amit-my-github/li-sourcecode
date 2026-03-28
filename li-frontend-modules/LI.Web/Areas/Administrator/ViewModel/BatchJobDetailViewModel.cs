using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Batch job detail view model class
    /// </summary>
    public class BatchJobDetailViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobDetailViewModel"/> class.
        /// </summary>
        public BatchJobDetailViewModel()
        {
            BatchJobRunDetails = new List<BatchJobRunDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the batch job identifier.
        /// </summary>
        /// <value>
        /// The batch job identifier.
        /// </value>
        public long BatchJobId { get; set; }

        /// <summary>
        /// Gets or sets the job code.
        /// </summary>
        /// <value>
        /// The job code.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.JobCode))]
        public string JobCode { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Description))]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the toc recipients.
        /// </summary>
        /// <value>
        /// The to recipients.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.BatchJobConfigurationEmailToText))]
        public string ToRecipients { get; set; }

        /// <summary>
        /// Gets or sets the cc recipients.
        /// </summary>
        /// <value>
        /// The cc recipients.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.BatchJobConfigurationEmailCcText))]
        public string CcRecipients { get; set; }

        /// <summary>
        /// Gets or sets the batch job run details.
        /// </summary>
        /// <value>
        /// The batch job run details.
        /// </value>
        public ICollection<BatchJobRunDetail> BatchJobRunDetails { get; private set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether configuration tab is visible or not.
        /// </summary>
        /// <value>
        /// True if configuration tab is visible ; otherwise false.
        /// </value>
        public bool IsShowConfigTab { get; set; }

        #endregion
    }
}