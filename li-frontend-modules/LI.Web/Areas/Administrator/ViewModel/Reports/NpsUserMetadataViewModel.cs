using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// NPS user meta data view model class
    /// </summary>
    public class NpsUserMetadataViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsUserMetadataViewModel"/> class.
        /// </summary>
        public NpsUserMetadataViewModel()
        {
            PreviousNpsScores = new List<NpsReportChartData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserName))]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the first log on date.
        /// </summary>
        /// <value>
        /// The first log on date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.FirstLogOnDate))]
        public DateTime? FirstLogOnDate { get; set; }

        /// <summary>
        /// Gets or sets the total log on count.
        /// </summary>
        /// <value>
        /// The total log on count.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TotalLogOnCount))]
        public string TotalLogOnCount { get; set; }

        /// <summary>
        /// Gets or sets the total searches.
        /// </summary>
        /// <value>
        /// The total searches.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TotalSearches))]
        public string TotalSearches { get; set; }

        /// <summary>
        /// Gets or sets the total document clicks.
        /// </summary>
        /// <value>
        /// The total document clicks.
        /// </value>        
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TotalDocumentClicks))]
        public string TotalDocumentClicks { get; set; }

        /// <summary>
        /// Gets or sets the total dossiers created.
        /// </summary>
        /// <value>
        /// The total dossiers created.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TotalDossiersCreated))]
        public string TotalDossiersCreated { get; set; }

        /// <summary>
        /// Gets or sets the total alerts created.
        /// </summary>
        /// <value>
        /// The total alerts created.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TotalAlertsCreated))]
        public string TotalAlertsCreated { get; set; }

        /// <summary>
        /// Gets the previous NPS scores.
        /// </summary>
        /// <value>
        /// The previous NPS scores.
        /// </value>
        public ICollection<NpsReportChartData> PreviousNpsScores { get; private set; }

        #endregion
    }
}