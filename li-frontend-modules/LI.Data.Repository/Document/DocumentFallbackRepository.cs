using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document fallback repository class
    /// </summary>
    public class DocumentFallbackRepository : RepositoryBase, IDocumentFallbackRepository
    {
        #region Methods

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <returns>
        /// Returns all document fallback data
        /// </returns>
        public ICollection<DocumentFallback> GetAll()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentFallbacks.Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the document fallback settings.
        /// </summary>
        /// <returns>
        /// Returns document fallback.
        /// </returns>
        public ICollection<DocumentFallbackDTO> GetDocumentFallbackSettings()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentFallbacks
                    .GroupJoin(ctx.Companies, documentFallback => documentFallback.CompanyId, company => company.CompID, (documentFallback, company) => new { documentFallback, company })
                    .SelectMany(x => x.company.DefaultIfEmpty(), (df, c) => new { df, c })
                    .Where(y => y.df.documentFallback.CompanyId == y.c.CompID)
                    .Select(x => new DocumentFallbackDTO
                    {
                        Id = x.df.documentFallback.Id,
                        CompanyId = x.df.documentFallback.CompanyId,
                        PresentationType = x.df.documentFallback.PresentationType,
                        CompanyName = x.c.Name,
                        ActivationDate = x.df.documentFallback.ActivationDate,
                        Publisher = x.df.documentFallback.Publisher,
                        Source = x.df.documentFallback.Source
                    }).OrderBy(x => x.Publisher).ThenBy(x => x.Source).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Determines whether is fallback exist the specified publisher name.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="sourceName">Name of the source.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///    Returns true if fallback exists otherwise false.
        /// </returns>
        public bool IsFallbackExist(string publisherName, string sourceName, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.DocumentFallbacks.Where(f => f.Publisher == publisherName && f.CompanyId == null).Select(f => f);
                var count = !string.IsNullOrWhiteSpace(sourceName) ? query.Count(f => f.Source == sourceName && f.CompanyId == null) : query.Count(f => f.Source == null);
                if (count == 0 && companyId > 0)
                {
                    var companyQuery = ctx.DocumentFallbacks.Where(f => f.Publisher == publisherName && f.CompanyId == companyId).Select(f => f);
                    count = !string.IsNullOrWhiteSpace(sourceName) ? companyQuery.Count(f => f.Source == sourceName && f.CompanyId == companyId) : companyQuery.Count(f => f.Source == null);
                }
                return count > 0;
            }
        }

        /// <summary>
        /// Deletes the specified fallback identifier.
        /// </summary>
        /// <param name="documentFallbackId">The document fallback identifier.</param>
        public void Delete(long documentFallbackId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var fallback = ctx.DocumentFallbacks.FirstOrDefault(item => item.Id == documentFallbackId);
                if (fallback != null)
                {
                    ctx.DocumentFallbacks.Remove(fallback);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the document fallback by identifier.
        /// </summary>
        /// <param name="documentFallbackId">The document fallback identifier.</param>
        /// <returns>
        /// Returns Document Fallback
        /// </returns>
        public DocumentFallback GetDocumentFallbackById(long documentFallbackId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentFallbacks.FirstOrDefault(fallback => fallback.Id == documentFallbackId);
            }
        }

        /// <summary>
        /// Adds the specified document fallback settings.
        /// </summary>
        /// <param name="documentFallback">The document fallback.</param>
        public void Add(DocumentFallback documentFallback)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.DocumentFallbacks.Add(documentFallback);
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}