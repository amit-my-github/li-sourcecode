namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Logo class
    /// </summary>
    public class Logo
    {
        /// <summary>
        /// Gets or sets the image logo.
        /// </summary>
        /// <value>
        /// The image logo.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] LogoImage { get; set; }

        /// <summary>
        /// Gets or sets the image logo content type.
        /// </summary>
        /// <value>
        /// The image logo content type.
        /// </value>
        public string LogoImageContentType { get; set; }

    }
}
