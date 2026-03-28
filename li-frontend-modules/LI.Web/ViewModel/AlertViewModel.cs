using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Search;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Alert view model class
    /// </summary>
    public class AlertViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertViewModel"/> class.
        /// </summary>
        public AlertViewModel()
        {
            CustomFilterIds = new List<int>();
            AppliedFilterSuggestions = new List<FilterSuggestion>();
            Sources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [MaximumLength(Alert.Name)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Note))]
        [MaximumLength(Alert.Remarks)]
        [InputValidation]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show on homepage.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show on homepage; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.PersonalHomepage))]
        public bool IsShowOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is email; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SaveAlertEmail))]
        public bool IsEmail { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets the day.
        /// </summary>
        /// <value>
        /// The day.
        /// </value>
        public string Day { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is newsletter.
        /// </summary>
        /// <value>
        /// True, if this instance is newsletter; otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Newsletter))]
        public bool IsNewsletter { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }


        /// <summary>
        /// Gets or sets the custom filter ids.
        /// </summary>
        /// <value>
        /// The custom filter ids.
        /// </value>
        public ICollection<int> CustomFilterIds { get; set; }

        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public LI.Model.BusinessModel.Awareness.SearchInformation SearchInfo { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the is edit.
        /// </summary>
        /// <value>
        /// The is edit.
        /// </value>
        public bool? IsEdit { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the newsletter list.
        /// </summary>
        /// <value>
        /// The newsletter list.
        /// </value>
        public Dictionary<string, string> Dossiers { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public Dictionary<string, string> SubDossiers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is advance mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is advance mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdvanceMode { get; set; }

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public string Response { get; set; }

        /// <summary>
        /// Gets or sets the call from.
        /// </summary>
        /// <value>
        /// The call from.
        /// </value>
        public string CallFrom { get; set; }

        /// <summary>
        /// Gets or sets the date filter start value.
        /// </summary>
        /// <value>
        /// The date filter start value.
        /// </value>
        public string DateFilterStartValue { get; set; }

        /// <summary>
        /// Gets or sets the date filter end value.
        /// </summary>
        /// <value>
        /// The date filter end value.
        /// </value>
        public string DateFilterEndValue { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Gets or sets the is call from homepage.
        /// </summary>
        /// <value>
        /// The is call from homepage.
        /// </value>
        public bool? IsCallFromHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit search profile.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is edit search profile; otherwise, <c>false</c>.
        /// </value>
        public bool IsEditSearchProfile { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the applied filter suggestions.
        /// </summary>
        /// <value>
        /// The applied filter suggestions.
        /// </value>
        public ICollection<FilterSuggestion> AppliedFilterSuggestions { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        [MaximumLength(Dossier.Name)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SaveAlertDossierName))]
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the name of the sub dossier.
        /// </summary>
        /// <value>
        /// The name of the sub dossier.
        /// </value>
        [InputValidation]
        [MaximumLength(DossierHeader.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SaveAlertSubDossierName))]
        public string SubDossierName { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; set; }

        /// <summary>
        /// Gets or sets the linked alert dossier.
        /// </summary>
        /// <value>
        /// The linked alert dossier.
        /// </value>
        public ICollection<AlertNewsletterViewModel> MappedAlertDossiers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is separate cc.
        /// </summary>
        /// <value>
        /// true value indicate that send a separate mail for each journal.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AlertPreviewSeparateEachIssue))]
        public bool IsSeparateCc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is multiple sources.
        /// </summary>
        /// <value>
        /// true indicate multiple sources has been selected.
        /// </value>
        public bool IsMultipleSources { get; set; }

        /// <summary>
        /// Gets or sets the ecli filter.
        /// </summary>
        /// <value>
        /// The ecli filter.
        /// </value>
        public string EcliFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show alert link message.
        /// </summary>
        /// <value>
        ///   true, if this instance is show alert link message; otherwise, false.
        /// </value>
        public bool IsShowOtherUserDossiersConnectedMessage { get; set; }

        #endregion
    }
}