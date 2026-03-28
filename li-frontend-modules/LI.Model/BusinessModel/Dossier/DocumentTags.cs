namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Document tags class
    /// </summary>
    public class DocumentTags
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the isselected.
        /// </summary>
        /// <value>
        /// The isselected.
        /// </value>
        public bool? IsSelected { get; set; }

        /// <summary>
        /// Gets or sets the is partialselected.
        /// </summary>
        /// <value>
        /// The is partialselected.
        /// </value>
        public bool? IsPartialSelected { get; set; }  
    }
}