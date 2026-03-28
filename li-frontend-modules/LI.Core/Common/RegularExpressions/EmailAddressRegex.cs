namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Email address regex class
    /// </summary>
    public static class EmailAddressRegex
    {
        #region Member variables

        /// <summary>
        /// The default
        /// </summary>
        public const string Default = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$";

        /// <summary>
        /// The email address 
        /// </summary>
        public const string Email = @"^[a-zA-Z0-9_\.'&\$\-\+]+@([a-zA-Z0-9_-]+\.)+[a-zA-Z0-9_-]{2,10}$";

        #endregion
    }
}
