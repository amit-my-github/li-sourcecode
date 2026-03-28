namespace LI.Core.Extensions.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {

        #region Methods

        /// <summary>
        /// Initializes the test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void InitializeTest()
        {
            // Keep empty
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        protected static void CleanupTest()
        {
            // Keep empty
        }

        #endregion
    }
}
