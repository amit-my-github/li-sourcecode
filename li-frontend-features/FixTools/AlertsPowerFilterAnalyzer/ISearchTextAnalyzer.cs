using System.Data;
namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the search text analyzer.
    /// </summary>
    public interface ISearchTextAnalyzer
    {
        #region Methods

        /// <summary>
        /// Executes the specified alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        void Execute(DataRow alert, bool isAlertMigrationRequired);

        #endregion

    }
}