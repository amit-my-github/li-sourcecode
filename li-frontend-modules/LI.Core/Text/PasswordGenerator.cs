using System;
using System.Text;

namespace LI.Core.Text
{
    /// <summary>
    /// Password generator Class.
    /// </summary>
    public static class PasswordGenerator
    {
        #region Methods

        /// <summary>
        /// Generates the password.
        /// </summary>
        /// <returns>Returns Password.</returns>
        public static string GeneratePassword()
        {
            const string validPasswordString = "ABK012345LMNOPQRSTUV89WXYZjkCDEFGHIJlmnop#qrstuvwxyz67abcdefghi@";
            const int passwordLength = 6;
            Random randomPassword = new Random();
            StringBuilder firstHalfofPassword = new StringBuilder();
            StringBuilder secondHalfofPassword = new StringBuilder();
            for (var i = 1; i <= passwordLength; i++)
            {
                secondHalfofPassword.Append(validPasswordString[randomPassword.Next(validPasswordString.Length)]);
                firstHalfofPassword.Append(validPasswordString[randomPassword.Next(validPasswordString.Length)]);
            }
            return firstHalfofPassword.Append(secondHalfofPassword).ToString();
        }

        #endregion
    }
}


