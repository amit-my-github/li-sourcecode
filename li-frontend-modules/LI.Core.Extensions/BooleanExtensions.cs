namespace LI.Core.Extensions
{
    /// <summary>
    /// Boolean extension class.
    /// </summary>
    public static class BooleanExtensions
    {
        #region Methods

        /// <summary>
        /// To the yes no.
        /// </summary>
        /// <param name="value">if set to <c>true</c> value.</param>
        /// <returns></returns>
         public static string ToYesNo(this bool value)
         {
             return value ? "Yes" : "No";
         }

        #endregion
    }
}
