using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Law conversion import data class
    /// </summary>
    public class LawConversionImportData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionImportData"/> class.
        /// </summary>
        public LawConversionImportData()
        {
            Entries = new List<LawConversionImportEntry>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the entries.
        /// </summary>
        /// <value>
        /// The entries.
        /// </value>
        [Newtonsoft.Json.JsonProperty("entries")]
        public ICollection<LawConversionImportEntry> Entries { get; private set; }

        #endregion
    }
}
