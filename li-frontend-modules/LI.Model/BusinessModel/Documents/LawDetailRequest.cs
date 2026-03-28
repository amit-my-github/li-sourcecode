namespace LI.Model.BusinessModel.Documents
{

    /// <summary>
    /// Law detail request class
    /// </summary>
    public class LawDetailRequest
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the index of the document.
        /// </summary>
        /// <value>
        /// The index of the document.
        /// </value>
        public int? DocumentIndex { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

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
        /// Gets or sets the is from awareness.
        /// </summary>
        /// <value>
        /// The is from awareness.
        /// </value>
        public bool? IsFromAwareness { get; set; }
        
    }
}
