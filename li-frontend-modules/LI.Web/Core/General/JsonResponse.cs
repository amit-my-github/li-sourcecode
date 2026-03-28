namespace LI.Web.Core.General
{
    /// <summary>
    /// Json response class
    /// </summary>
    public class JsonResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="JsonResponse"/> is success.
        /// </summary>
        /// <value>
        ///   <c>true</c> if success; otherwise, <c>false</c>.
        /// </value>
        public bool Success { get; set; }
        
        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public object Data { get; set; }
        
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        #endregion

    }
}