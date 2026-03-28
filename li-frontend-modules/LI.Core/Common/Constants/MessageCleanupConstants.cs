namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Message cleanup constants
    /// </summary>
    public static class MessageCleanupConstants
    {
        #region Constants

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR1 = "User status is found Deactivated since a year";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR2 = "User never logged-in into LI and status is found Deactivated";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR3 = "User status is found Deactivated and had logged-in into LI before a year";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR4 = "User status is found Blocked since a year";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR5 = "User contract is expired before 6 months";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelUserR6 = "User is deleted because company is soft deleted";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string HardDelUser = "User is deleted since a year";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string HardDelCompanyUser = "User is deleted because company is hard deleted";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDelCompany = "Company is expired before 6 months";

        /// <summary>
        /// The hard delete
        /// </summary>
        public const string HardDeleteCompany = "Company is deleted before a year OR company is deleted and has contract expired before a year";

        #endregion
    }
}
