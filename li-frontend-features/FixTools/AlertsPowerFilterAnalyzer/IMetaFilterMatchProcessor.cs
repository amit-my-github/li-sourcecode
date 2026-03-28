using AlertsPowerFilterAnalyzer.Alerts;
using System.Collections.Generic;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the meta filter match.
    /// </summary>
    public interface IMetaFilterMatchProcessor
    {
        /// <summary>
        /// Match all define regex from config file.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        /// <returns>
        /// Returns Power filter analysis result
        /// </returns>
        PowerFilterAnalysisResult GetPowerfilters(PowerFilterAnalysisResult result, Alert alertInfo, bool isAlertMigrationRequired);
    }
}