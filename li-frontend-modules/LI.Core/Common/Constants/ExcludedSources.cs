using System.Collections.Generic;

namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Excluded sources class
    /// </summary>
    public static class ExcludedSources
    {
        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public static ICollection<string> Sources => new List<string> { "Image", "Image VBGOW", "Praktizijns_Image" };
    }
}
