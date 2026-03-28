namespace LI.AlertsSender.Common
{
    /// <summary>
    /// MessageConstants class contains the message constants displayed to the user on console.
    /// </summary>
    public static class MessageConstants
    {
        #region Constants

        /// <summary>
        /// The message to show when the user supplies invalid argument
        /// </summary>
        public const string InvalidArgument = "Argument supplied by the user is invalid.";

        /// <summary>
        /// The message to show for argument usage 
        /// </summary>
        public const string ArgumentUsage = "Usage: AlertsSender [AlertId] [UserId]";

        /// <summary>
        /// The message to show as an argument example1
        /// </summary>
        public const string ArgumentExample1 = "Example: AlertsSender";

        /// <summary>
        /// The message to show as an argument example2 
        /// </summary>
        public const string ArgumentExample2 = "Example: AlertsSender AlertId:100,101 UserId:1,2";

        /// <summary>
        /// The error message to show when no email address exists
        /// </summary>
        public const string NoEmailAddressExists = "No email address exists for sending email";

        /// <summary>
        /// The error message to show when an error occurs while sending email
        /// </summary>
        public const string ErrorInSendingEmail = "Error while sending the mail.";

        #endregion
    }
}
