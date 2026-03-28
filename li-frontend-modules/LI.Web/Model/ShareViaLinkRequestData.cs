using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// ShareViaLinkRequest class 
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class ShareViaLinkRequestData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the campaign.
        /// </summary>
        /// <value>
        /// The campaign.
        /// </value>
        public string Campaign { get; set; }

        /// <summary>
        /// Gets or sets the channel.
        /// </summary>
        /// <value>
        /// The channel.
        /// </value>
        public string Channel { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier name.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        public string Dossier { get; set; }

        /// <summary>
        /// Gets or sets the title of article/document shared.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [AllowHtml]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the URL of article/document shared.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the description of article/document shared.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [AllowHtml]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether article store in default dossier.
        /// </summary>
        /// <value>
        /// true if store in default dossier otherwise false
        /// </value>
        public bool SelectDossier { get; set; }

        #endregion
    }
}