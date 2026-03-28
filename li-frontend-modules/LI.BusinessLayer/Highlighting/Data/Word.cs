namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Word class
    /// </summary>
    public class Word
    {

        #region Propeties

        /// <summary>
        /// Gets or sets the pre text.
        /// </summary>
        /// <value>
        /// The pre text.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PreText")]
        public string PreText { get; set; }

        /// <summary>
        /// Gets or sets the post text.
        /// </summary>
        /// <value>
        /// The post text.
        /// </value>
        public string PostText { get; set; }
        
        #endregion

    }
}
