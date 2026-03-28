using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Awareness sent dto class
    /// </summary>
    /// <seealso cref="AwarenessSent" />
    [Serializable]
    public class AwarenessSentDTO : AwarenessSent
    {
      
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether it allow automatic create new awareness sent record.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow automatic create new awareness sent record; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAutoCreate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is bookshelf and dossier alert.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is bookshelf and dossier alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsBookshelfAndDossierAlert { get; set; }
        
        #endregion
    }
}
