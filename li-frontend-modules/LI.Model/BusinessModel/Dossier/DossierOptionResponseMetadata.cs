namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier option response metadata class
    /// </summary>
    public class DossierOptionResponseMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show tag link.
        /// </summary>
        /// <value>
        /// True, if is show tag link otherwise false.
        /// </value>
        public bool ShowTagLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show public dossier link.
        /// </summary>
        /// <value>
        /// True if show public dossier link otherwise, false.
        /// </value>
        public bool ShowPublicDossierLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change owner.
        /// </summary>
        /// <value>
        /// True, if is show change owner otherwise false.
        /// </value>
        public bool ShowChangeOwner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change features.
        /// </summary>
        /// <value>
        /// True if show change features otherwise false.
        /// </value>
        public bool ShowChangeFeatures { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show share.
        /// </summary>
        /// <value>
        /// True if show share otherwise false.
        /// </value>
        public bool ShowShare { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show PDF.
        /// </summary>
        /// <value>
        /// True if show PDF otherwise false.
        /// </value>
        public bool ShowPdf { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show add to parent newsletter.
        /// </summary>
        /// <value>
        /// True if show add to parent newsletter otherwise false.
        /// </value>
        public bool ShowAddToHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show delete.
        /// </summary>
        /// <value>
        /// True if show delete otherwise false.
        /// </value>
        public bool ShowDelete { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show XML.
        /// </summary>
        /// <value>
        /// True if show XML; otherwise,false.
        /// </value>
        public bool ShowXml{ get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether, dossier is on homepage.
        /// </summary>
        /// <value>
        /// True, if dossier is on homepage; otherwise, false.
        /// </value>
        public bool IsDossierOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether dossier is shared.
        /// </summary>
        /// <value>
        /// True, if is shared; otherwise, false.
        /// </value>
        public bool IsShared { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show newsletter.
        /// </summary>
        /// <value>
        /// True, if show newsletter; otherwise, false.
        /// </value>
        public bool ShowNewsletter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is newsletter subscribed.
        /// </summary>
        /// <value>
        /// true, if newsletter subscribed; otherwise, false.
        /// </value>
        public bool IsNewsletterSubscribed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show link to alert option.
        /// </summary>
        /// <value>
        ///   <c>true</c> if link to alert option is available; otherwise, <c>false</c>.
        /// </value>
        public bool ShowLinkToAlert { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dossier mapped with alert.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance of dossier mapped with alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsDossierMappedWithAlert { get; set; }

        #endregion
    }
}