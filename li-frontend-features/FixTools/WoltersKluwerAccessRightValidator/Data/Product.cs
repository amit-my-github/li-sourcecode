namespace WoltersKluwerAccessRightValidator.Data
{
    /// <summary>
    /// Product class
    /// </summary>
    public class Product
    {
        #region Properties

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether product exist in new.
        /// </summary>
        /// <value>
        ///   <c>true</c> if product exist in new; otherwise, <c>false</c>.
        /// </value>
        public bool ExistInNew { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether product exist in old.
        /// </summary>
        /// <value>
        ///   <c>true</c> if product exist in old; otherwise, <c>false</c>.
        /// </value>
        public bool ExistInOld { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is found.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is found; otherwise, <c>false</c>.
        /// </value>
        public bool IsFound { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        #endregion

    }
}
