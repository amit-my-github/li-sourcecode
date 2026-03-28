namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    ///  Step information class.
    /// </summary>
    public class StepInformation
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
        /// Gets or sets the SubtopicId.
        /// </summary>
        /// <value>
        /// The SubtopicId.
        /// </value>
        public long SubtopicId { get; set; }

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

        /// <summary>
        /// Gets or sets a sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the isEnabled.
        /// </summary>
        /// <value>
        /// The isEnabled.
        /// </value>
        public bool IsEnabled { get; set; }

        #endregion
    }
}
