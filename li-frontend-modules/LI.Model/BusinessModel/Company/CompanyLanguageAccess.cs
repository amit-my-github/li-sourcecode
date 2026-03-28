namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company language access class
    /// </summary>
    public class CompanyLanguageAccess
    {
        #region Properties

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        public long LanguageId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is access; otherwise, <c>false</c>.
        /// </value>
        public bool IsAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is default.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is default; otherwise, <c>false</c>.
        /// </value>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode { get; set; }

        #endregion
    }
}
