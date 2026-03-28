using System;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request
{
    /// <summary>
    /// Order confirmation redirection class
    /// </summary>
    [Serializable]
    public class OrderConfirmationRedirection
    {
        #region Properties

        /// <summary>
        /// Gets or sets the success URL.
        /// </summary>
        /// <value>
        /// The success URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string SuccessUrl { get; set; }

        /// <summary>
        /// Gets or sets the fail URL.
        /// </summary>
        /// <value>
        /// The fail URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FailUrl { get; set; }

        /// <summary>
        /// Gets or sets the cancel URL.
        /// </summary>
        /// <value>
        /// The cancel URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string CancelUrl { get; set; }

        #endregion
    }
}
