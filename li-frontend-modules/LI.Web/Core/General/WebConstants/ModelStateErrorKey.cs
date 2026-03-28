namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// Constants for ModelState Error Keys.
    /// </summary>
    public static class ModelStateErrorKey
    {
        #region Registration

        /// <summary>
        /// The invalid captcha
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public const string InvalidCaptcha = "InvalidCaptcha";

        /// <summary>
        /// The current password not correct
        /// </summary>
        public const string CurrentPasswordNotCorrect = "CurrentPasswordNotCorrect";

        /// <summary>
        /// The password like email main
        /// </summary>
        public const string PasswordLikeEmailMain = "PasswordLikeEmailMain";

        /// <summary>
        /// Tag name exceeds maximum length.
        /// </summary>
        public const string TagNameExceedMaxLength = "TagNameExceedMaxLength";

        /// <summary>
        /// Tag name already exists.
        /// </summary>
        public const string TagNameAlreadyExist = "TagNameAlreadyExist";

        /// <summary>
        /// Tag names are duplicate.
        /// </summary>
        public const string TagNameAreDuplicate = "TagNameAreDuplicate";

        /// <summary>
        /// The admin internal content file
        /// </summary>
        public const string AdminInternalContentFile = "AdminInternalContentFile";

        /// <summary>
        /// The invalid schedule date
        /// </summary>
        public const string InvalidScheduleDate = "InvalidScheduleDate";

        /// <summary>
        /// The empty field
        /// </summary>
        public const string EmptyField = "EmptyField";

        #endregion
    }
}