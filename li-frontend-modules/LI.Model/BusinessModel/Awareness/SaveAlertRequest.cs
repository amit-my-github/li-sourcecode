using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Save alert request class
    /// </summary>
    public class SaveAlertRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveAlertRequest"/> class.
        /// </summary>
        public SaveAlertRequest()
        {
            Sources = new List<string>();
            AppliedFilterSuggestions = new List<FilterSuggestion>();
            Filters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show on homepage.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show on homepage; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is email; otherwise, <c>false</c>.
        /// </value>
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
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public SearchInformation SearchInformation { get; set; }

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
        public bool IsEdit { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit search profile.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is edit search profile; otherwise, <c>false</c>.
        /// </value>
        public bool IsEditSearchProfile { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the applied filter suggestions.
        /// </summary>
        /// <value>
        /// The applied filter suggestions.
        /// </value>
        public ICollection<FilterSuggestion> AppliedFilterSuggestions { get; private set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the name of the sub dossier.
        /// </summary>
        /// <value>
        /// The name of the sub dossier.
        /// </value>
        public string SubDossierName { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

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
        /// List of linked alert to newsletter dossier.
        /// </value>
        public ICollection<DossierAlertMappingDetails> MappedAlertDossiers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is separate cc.
        /// </summary>
        /// <value>
        /// true value indicate that send a separate mail for each journal.
        /// </value>
        public bool? IsSeparateCc { get; set; }

        #endregion
    }
}