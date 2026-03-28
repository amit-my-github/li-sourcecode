namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Logout response class
    /// </summary>
    public class LogOffResponse
    {

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [logged on another pc].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [logged on another pc]; otherwise, <c>false</c>.
        /// </value>
// ReSharper disable InconsistentNaming
        public bool LoggedOnAnotherPC { get; set; }
// ReSharper restore InconsistentNaming

    }
}
