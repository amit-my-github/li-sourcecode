using System.Diagnostics.CodeAnalysis;

namespace LI.Configuration.Test.TestConfiguration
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
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void InitializeTest()
        {
            InitializeMock();
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void CleanupTest()
        {

        }

        /// <summary>
        /// Initializes the mock.
        /// </summary>
        private static void InitializeMock()
        {

        }

        #endregion
    }
}
