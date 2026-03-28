using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Alert Newsletter model class
    /// </summary>
    public class AlertNewsletterViewModel
    {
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
        /// Gets or sets a value indicating whether this <see cref="AlertNewsletterViewModel"/> is deleted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deleted; otherwise, <c>false</c>.
        /// </value>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the linked alert newsletter identifier.
        /// </summary>
        /// <value>
        /// The linked alert newsletter identifier.
        /// </value>
        public int LinkedAlertNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public Dictionary<long, string> SubDossiers { get; set; }
    }
}