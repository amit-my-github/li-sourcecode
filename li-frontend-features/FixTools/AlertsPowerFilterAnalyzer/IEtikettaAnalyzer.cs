using AlertsPowerFilterAnalyzer.Alerts;
using System.Collections.Generic;


namespace AlertsPowerFilterAnalyzer
{

    /// <summary>
    /// Interface for the etiketta analyzer.
    /// </summary>
    public interface IEtikettaAnalyzer
    {

        /// <summary>
        /// Analyzes the specified filter text.
        /// </summary>
        /// <param name="cleanedSearchtext">The filter text.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        /// <returns>
        /// Returns power filter analysis result
        /// </returns>
        PowerFilterAnalysisResult Analyze(string cleanedSearchtext, Alert alertInfo, bool isAlertMigrationRequired);
    }
}