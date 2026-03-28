using LI.WebApi.Core.Common;
using System.Linq;

namespace LI.WebApi.Core.Security
{
    /// <summary>
    /// Text formatter class
    /// </summary>
    public static class TextFormatter
    {
        #region Methods

        /// <summary>
        /// Removes the unsafe characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns string without unsafe characters</returns>
        public static string RemoveUnsafeCharacters(string value)
        {
            var updatedValue = string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                var characters = WebApiConfiguration.UnsafeCharacters.Split('|');
                updatedValue = characters.Aggregate(value, (current, character) => current.Replace(character, string.Empty));
            }
            return updatedValue;
        }

        #endregion
    }
}