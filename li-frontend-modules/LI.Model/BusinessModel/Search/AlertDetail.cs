using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Alert detail class
    /// </summary>
    public class AlertDetail
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertDetail"/> class.
        /// </summary>
        public AlertDetail()
        {
            SourceDetail = new List<string>();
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
        /// Gets or sets the note.
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        public string Note { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        /// <summary>
        /// Gets or sets the source detail.
        /// </summary>
        /// <value>
        /// The source detail.
        /// </value>
        public ICollection<string> SourceDetail { get; private set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets from date.
        /// </summary>
        /// <value>
        /// From date.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets to date.
        /// </summary>
        /// <value>
        /// To date.
        /// </value>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets the is site changed.
        /// </summary>
        /// <value>
        /// The is site changed.
        /// </value>
        public bool? IsSiteChanged { get; set; }

        /// <summary>
        /// Gets or sets the is alert criteria changed.
        /// </summary>
        /// <value>
        /// The is alert criteria changed.
        /// </value>
        public bool? IsAlertCriteriaChanged { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the alert sent.
        /// </summary>
        /// <value>
        /// The alert sent.
        /// </value>
        public DateTime? AlertSent { get; set; }

        /// <summary>
        /// Gets or sets the type of the execution search.
        /// </summary>
        /// <value>
        /// The type of the execution search.
        /// </value>
        public string ExecutionSearchType { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        #endregion
    }
}
