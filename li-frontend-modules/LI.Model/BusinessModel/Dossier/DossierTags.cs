namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier tags class
    /// </summary>
    public class DossierTags
    {

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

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
    }
}