using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Data
{
	/// <summary>
	/// Decaf data class
	/// </summary>
	[Serializable]
    public class DecafData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DecafData"/> class.
        /// </summary>
        public DecafData()
        {
            CustomAttributes = new List<CustomMetadata>();
            LegalGrounds = new List<Decision>();
            Claims = new List<Decision>();
			Particularities = new List<Decision>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the custom attributes.
        /// </summary>
        /// <value>
        /// The custom attributes.
        /// </value>
        public ICollection<CustomMetadata> CustomAttributes { get; private set; }

        /// <summary>
        /// Gets the legal grounds.
        /// </summary>
        /// <value>
        /// The legal grounds.
        /// </value>
        public ICollection<Decision> LegalGrounds { get; private set; }

        /// <summary>
        /// Gets the claims.
        /// </summary>
        /// <value>
        /// The claims.
        /// </value>
        public ICollection<Decision> Claims { get; private set; }

		/// <summary>
		/// Gets the particularities.
		/// </summary>
		/// <value>
		/// The particularities.
		/// </value>
		public ICollection<Decision> Particularities { get; private set; }

        #endregion
    }
}
