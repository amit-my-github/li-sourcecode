namespace LI.BusinessLayer.Messaging.Models
{
    /// <summary>
    /// Message class
    /// </summary>
    /// <typeparam name="T">Type of data</typeparam>
    public class Message<T>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        public string UiCultureCode { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public T Data { get; set; }

        /// <summary>
        /// Gets or sets the report requested by.
        /// </summary>
        /// <value>
        /// The report requested by.
        /// </value>
        public int ReportRequestedBy { get; set; }

        #endregion
    }
}
