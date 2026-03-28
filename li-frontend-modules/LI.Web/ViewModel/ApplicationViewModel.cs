namespace LI.Web.ViewModel
{

    /// <summary>
    /// Application view model class
    /// </summary>
    public class ApplicationViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; } 
        
        #endregion
    }
}