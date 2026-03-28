namespace LI.Web.ViewModel.HelpCenter
{
    /// <summary>
    /// Step detail view model class
    /// </summary>
    public class StepDetailViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the image.
        /// </summary>
        /// <value>
        /// The image.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] StepImage { get; set; }

        /// <summary>
        /// Gets or sets content type.
        /// </summary>
        /// <value>
        /// The content type.
        /// </value>
        public string StepImageContentType { get; set; }

        #endregion
    }
}