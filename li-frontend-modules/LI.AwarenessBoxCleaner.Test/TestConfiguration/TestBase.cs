namespace LI.AwarenessBoxCleaner.Test.TestConfiguration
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
            InitializeExpect();
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void CleanupTest()
        {
            // Keep empty
        }

        /// <summary>
        /// Initializes the expect.
        /// </summary>
        private static void InitializeExpect()
        {
            // Keep empty
        }

        #endregion
    }
}
