namespace LI.Web.ViewModel
{
    /// <summary>
    /// View Model of Tag Items of Dossier or Alert
    /// </summary>
    public class SelectionItemsViewModel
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
        public bool IsSelected { get; set; }

    }
}