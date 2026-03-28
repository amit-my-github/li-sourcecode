using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Extensions
{
    /// <summary>
    /// Highlighted document extensions class
    /// </summary>
    public static class HighlightedDocumentExtensions
    {
        #region Methods

        /// <summary>
        /// Gets the texts.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns texts
        /// </returns>
        public static ICollection<string> GetTexts(this IList<HighlightedDocument> documents, string id, string fieldName)
        {
            if (documents == null || documents.Count == 0)
                return new List<string>();

            var document = documents.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).Select(d => d).FirstOrDefault();
            return document != null && document.Fields != null && document.Fields.ContainsKey(fieldName) ? document.Fields[fieldName] : new List<string>();
        }

        #endregion
    }
}
