using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Highlight document repository class
    /// </summary>
    public class HighlightDocumentRepository : RepositoryBase, IHighlightDocumentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the highlighting information.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>Return highlight document information</returns>
        public HighlightDocumentDTO GetHighlightingInformation(string urlPrefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HighlightDocuments.Where(doc => doc.DocURLPrefix.Trim().Contains(urlPrefix.Trim())).Select(doc => new HighlightDocumentDTO { ID = doc.ID }).FirstOrDefault();
            }
        }

        #endregion
    }
}