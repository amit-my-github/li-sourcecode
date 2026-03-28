using System.Diagnostics.CodeAnalysis;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Position class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class Position
    {
        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the end.
        /// Token's ending offset, one greater than the position of the last character corresponding to this token in the source text.
        /// ref: https://lucene.apache.org/core/7_2_0/core/org/apache/lucene/analysis/tokenattributes/OffsetAttribute.html
        /// </summary>
        /// <value>
        /// The end.
        /// </value>
        public int End { get; set; }

        /// <summary>
        /// Gets the length.
        /// </summary>
        /// <value>
        /// The length.
        /// </value>
        public int Length => End - Start;

        /// <summary>
        /// Gets the actual end.
        /// </summary>
        /// <value>
        /// The actual end.
        /// </value>
        public int ActualEnd => End - 1;
    }
}