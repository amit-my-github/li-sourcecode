namespace LI.Core.Test.Common
{
    /// <summary>
    /// Test data class
    /// </summary>
    public static class TestData
    {
        #region Text

        /// <summary>
        /// Gets the text with accents.
        /// </summary>
        /// <value>
        /// The text with accents.
        /// </value>
        public static string TextWithAccents
        {
            get
            {
                var sbInput = new System.Text.StringBuilder();
                sbInput.Append("Test-");
                for (int isoChar = 192; isoChar <= 254; isoChar++)
                {
                    if (isoChar != 215 & isoChar != 247)
                    {
                        sbInput.Append((char)isoChar);
                    }
                }
                sbInput.Append((char) 376);
                sbInput.Append((char) 338);
                sbInput.Append((char) 339);
                return sbInput.ToString();
            }
        }
        #endregion
    }
}
