namespace LI.AlertsSelector.Common
{
    /// <summary>
    /// MessageConstants class contains the message constants displayed to the user on console.
    /// </summary>
    internal static class MessageConstants
    {
        #region Constants

        /// <summary>
        /// The message to show when the user supplies invalid argument
        /// </summary>
        public const string InvalidArgument = "Argument supplied by the user is invalid.";

        /// <summary>
        /// The message to show the usage argument
        /// </summary>
        public const string ArgumentUsage = "Usage: AlersSelector [alertId] [userId] [lastCheckDate]";

        /// <summary>
        /// The message to show the argument usage
        /// </summary>
        public const string ArgumentExample1 = "Example: AlertsSelector";

        /// <summary>
        /// The message to show as an argument usage of alert id and user id
        /// </summary>
        public const string ArgumentExample2 = "Example: AlertsSelector alertId:100,101 userId:1,2";

        /// <summary>
        /// The message to show as an argument usage of alert id, user id and last check date
        /// </summary>
        public const string ArgumentExample3 = "Example: AlertsSelector alertId:100,101 userId:1,2 lastCheckDate:23-03-2014";

        /// <summary>
        /// The message to show as an argument usage of intraday
        /// </summary>
        public const string ArgumentExample4 = "Example: AlertsSelector intraday:true";

        #endregion
    }
}
