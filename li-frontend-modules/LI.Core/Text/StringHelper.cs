using LI.Core.Common.Constants;
using System;

namespace LI.Core.Text
{
    /// <summary>
    /// String helper class
    /// </summary>
    public static class StringHelper
    {
        #region Methods

        /// <summary>
        /// Checks the maximum length and apply formatted text.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="maxCharLength">Maximum length of the character.</param>
        /// <param name="shouldTruncateMiddle">if set to <c>true</c> [should truncate middle].</param>
        /// <param name="increaseCharMaxLength">Maximum length of the increase character.</param>
        /// <returns>Returns truncated text and tooltip is display or not</returns>
        public static Tuple<string, bool> CheckMaxLengthAndApplyFormatText(string value, int maxCharLength, bool shouldTruncateMiddle, int increaseCharMaxLength)
        {
            var showTooltip = false;
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (shouldTruncateMiddle)
                {
                    increaseCharMaxLength += 2;
                    //2 - due to 1-1 space around [...] if middle truncation is ON
                }
                var calculatedLength = value.Trim().Length - maxCharLength;
                if (calculatedLength > increaseCharMaxLength)
                {
                    if (shouldTruncateMiddle)
                    {
                        value = value.Trim();
                        var leftCharsLen = Math.Ceiling(Convert.ToDouble(maxCharLength / 2));
                        var rightCharsLen = Math.Floor(Convert.ToDouble(maxCharLength / 2));
                        var leftString = value.Substring(0, Convert.ToInt32(leftCharsLen));
                        var rightString = Right(value, Convert.ToInt32(rightCharsLen));
                        value = leftString + " " + TextSymbol.MoreDots + " " + rightString;
                    }
                    else
                    {
                        value = value.Trim().Substring(0, maxCharLength) + TextSymbol.MoreDots;
                    }
                    showTooltip = true;
                }
            }
            return new Tuple<string, bool>(value, showTooltip);
        }

        /// <summary>
        /// Extracts the right most substring, based on length specified
        /// </summary>
        /// <param name="value">The string value.</param>
        /// <param name="length">The length.</param>
        /// <returns>Returns the right most substring</returns>
        private static string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        #endregion
    }
}
