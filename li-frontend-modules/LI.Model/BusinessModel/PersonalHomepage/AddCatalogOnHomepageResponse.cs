namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add catalog on homepage response class
    /// </summary>
    public class AddCatalogOnHomepageResponse
    {
        #region Properties  

        /// <summary>
        /// Gets or sets the is add catalog on homepages.
        /// </summary>
        /// <value>
        /// The is add catalog on homepages.
        /// </value>
        public IsItemAddOnHomepageResponse IsCatalogAddedOnHomepages { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
