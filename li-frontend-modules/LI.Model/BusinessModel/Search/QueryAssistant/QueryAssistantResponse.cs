using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.QueryAssistant
{
    /// <summary>
    /// Query assistant response class
    /// </summary>
    public class QueryAssistantResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryAssistantResponse"/> class.
        /// </summary>
        public QueryAssistantResponse()
        {
            LawAreas = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        public string SessionId { get; set; }

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        #endregion
    }
}
