namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Delete reason
    /// </summary>
    public static class CleanupMessageConstants
    {
        #region Constants

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteUserDeactivated = "SOFT_DEL_USER_R1";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteNotLogOnUser = "SOFT_DEL_USER_R2";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteSinceYearNotLogOnUser = "SOFT_DEL_USER_R3";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteBlockedUser = "SOFT_DEL_USER_R4";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteContractExpireUser = "SOFT_DEL_USER_R5";

        /// <summary>
        /// The soft delete
        /// </summary>
        public const string SoftDeleteCompanyDeletedUser = "SOFT_DEL_USER_R8";

        /// <summary>
        /// The hard delete
        /// </summary>
        public const string HardDeleteCompanyUser = "HARD_DEL_USER_R9";

        /// <summary>
        /// The hard delete
        /// </summary>
        public const string HardDeleteUser = "HARD_DEL_USER_R10";

        /// <summary>
        /// The hard delete company
        /// </summary>
        public const string HardDeleteMessage = "HARD_DELC_M";

        #endregion
    }
}
