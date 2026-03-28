using System.Collections;
using System.Collections.Generic;

namespace LI.SolrClient.Core.DataType
{
    /// <summary>
    /// Pivot field collection class
    /// </summary>
    public class PivotFieldCollection : IEnumerable<string>
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PivotFieldCollection"/> class.
        /// </summary>
        /// <param name="first">The first pivot field name.</param>
        /// <param name="second">The second pivot field name.</param>
        /// <param name="rest">The rest field names for pivoting.</param>
        public PivotFieldCollection(string first, string second, params string[] rest)
        {
            First = first;
            Second = second;
            Rest = rest;
        }
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets the first.
        /// </summary>
        /// <value>
        /// The first.
        /// </value>
        public string First { get; private set; }

        /// <summary>
        /// Gets the second.
        /// </summary>
        /// <value>
        /// The second.
        /// </value>
        public string Second { get; private set; }

        /// <summary>
        /// Gets the rest.
        /// </summary>
        /// <value>
        /// The rest.
        /// </value>
        public IEnumerable<string> Rest { get; private set; }

        #endregion
        
        #region Methods

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
        /// </returns>
        public IEnumerator<string> GetEnumerator()
        {
            yield return First;
            yield return Second;
            foreach (var i in Rest)
                yield return i;
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
        /// </returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            yield return First;
            yield return Second;
            foreach (var i in Rest)
                yield return i;
        }

        #endregion

    }
}
