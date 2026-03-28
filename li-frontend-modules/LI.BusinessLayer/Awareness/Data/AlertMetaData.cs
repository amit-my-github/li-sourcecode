using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness.Data
{
    /// <summary>
    /// Alert Meta Data Class
    /// </summary>
    public class AlertMetadata
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertMetadata"/> class.
        /// </summary>
        public AlertMetadata()
        {
            AdvanceFilters = new List<string>();
            Sources = new List<string>();
        }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the current content titles.
        /// </summary>
        /// <value>
        /// The current content titles.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the dossier.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the is show message.
        /// </summary>
        /// <value>
        /// The is show message.
        /// </value>
        public bool? IsShowMessage { get; set; }

        /// <summary>
        /// Gets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<string> AdvanceFilters { get; private set; }

        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the show separate cc message.
        /// </summary>
        /// <value>
        /// The show separate cc message.
        /// </value>
        public bool ShowSeparateCcMessage { get; set; }

    }
}
