using LI.SolrClient.Core;

namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr field query class
    /// </summary>
    public class SolrFieldQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="fieldValue">The field value.</param>
        public SolrFieldQuery(string fieldName, string fieldValue)
        {
            FieldName = fieldName;
            FieldValue = fieldValue;
            Quoted = true;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName { get; private set; }

        /// <summary>
        /// Gets the field value.
        /// </summary>
        /// <value>
        /// The field value.
        /// </value>
        public string FieldValue { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether query <see cref="SolrFieldQuery"/> is quoted. Default true.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        public bool Quoted { get; set; }

        /// <summary>
        /// A sloppy phrase query specifies a maximum "slop", or the number of positions tokens need to be moved to get a match. 
        /// e,g. q=text:"batman movie"~100. This example for the standard request handler will find all documents where "batman" occurs within 100 words of "movie": 
        /// </summary>
        /// <value>
        /// The slop.
        /// </value>
        public int? Slop { get; set; }

        /// <summary>
        /// Gets or sets the type of the escape.
        /// </summary>
        /// <value>
        /// The type of the escape.
        /// </value>
        public SpecialCharacterEscapeType? EscapeType { get; set; }

        #endregion
    }
}
