using LI.BusinessLayer.Highlighting.Data;
using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// Interface for the highlighting term provider.
    /// </summary>
    public interface IHighlightingTermProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns the highlighting terms.
        /// </returns>
        ICollection<string> GetHighlightTerms(ScopedSearcherRequest scopedSearcherRequest);

        /// <summary>
        /// Gets the free text highlight terms.
        /// </summary>
        /// <param name="textHighlightingTermsDetail">The text highlighting terms detail.</param>
        /// <returns>
        /// Returns highlight terms list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "boolean")]
        IDictionary<string, ICollection<Word>> GetFreeTextHighlightTerms(TextHighlightingTermsDetail textHighlightingTermsDetail);

        /// <summary>
        /// Gets the free text highlighted terms.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <returns>
        /// Returns term list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        TermResult GetFreeTextHighlightedTerms(IDictionary<string, ICollection<Word>> terms);

        /// <summary>
        /// Gets the refine terms.
        /// </summary>
        /// <param name="termResult">The term result.</param>
        /// <returns>
        /// Returns refine term list
        /// </returns>
        TermResult GetRefineTerms(TermResult termResult);

        #endregion
    }
}