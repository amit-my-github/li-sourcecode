namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Password regex class
    /// </summary>
    public static class PasswordRegex
    {
        #region Member variables

        /// <summary>
        /// The password validation
        /// </summary>
        public const string Password = @"^.*(?!.*\s)((?=.*[A-Z])(?=.*[a-z])(?=.*\d)|(?=.*[a-z])(?=.*\d)(?=.*[~!@#$€£%&*_+=`|\\[\](){}:;',.?/-])|(?=.*[A-Z])(?=.*\d)(?=.*[~!@#$€£%&*_+=`|\\[\](){}:;',.?/-])|(?=.*[A-Z])(?=.*[a-z])(?=.*[~!@#$€£%&*_+=`|\\[\](){}:;',.?/-])).{8,}$";

        #endregion
    }
}
