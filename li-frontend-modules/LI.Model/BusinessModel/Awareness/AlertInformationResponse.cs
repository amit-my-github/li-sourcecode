using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert information response class
    /// </summary>
    public class AlertInformationResponse
    {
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
        /// Gets or sets the is email.
        /// </summary>
        /// <value>
        /// The is email.
        /// </value>
        public bool? IsEmail { get; set; }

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
        /// Gets or sets the is show on homepage.
        /// </summary>
        /// <value>
        /// The is show on homepage.
        /// </value>
        public bool? IsShowOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is newsletter.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is newsletter; otherwise, <c>false</c>.
        /// </value>
        public bool? IsNewsletter { get; set; }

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
        /// Gets or sets the dossier list.
        /// </summary>
        /// <value>
        /// The dossier list.
        /// </value>
        public Dictionary<long,string> Dossiers { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public Dictionary<long,string> SubDossiers { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the is mapped with newsletter header.
        /// </summary>
        /// <value>
        /// The is mapped with newsletter header.
        /// </value>
        public bool? IsMappedWithNewsletterHeader { get; set; }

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
        /// true value indicate that send a seprate mail for eacj journal
        /// </value>
        public bool? IsSeparateCc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is multiple sources.
        /// </summary>
        /// <value>
        /// true indicate multiple sources has been selected.
        /// </value>
        public bool IsMultipleSources { get; set; }
    }
}