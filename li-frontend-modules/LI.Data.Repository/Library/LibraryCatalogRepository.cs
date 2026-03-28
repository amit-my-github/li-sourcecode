using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogRepository" />
    public class LibraryCatalogRepository : RepositoryBase, ILibraryCatalogRepository
    {
        #region Methods

        /// <summary>
        /// Gets the library catalog by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the catalog details</returns>
        public LibraryCatalogDTO GetLibraryCatalogByDocumentId(string id, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.DocumentId == id && x.CompanyId == companyId).Select(x => new LibraryCatalogDTO
                {
                    Publisher = x.Publisher,
                    PublicationDate = x.PublicationDate,
                    Isbn = x.Isbn,
                    Edition = x.Edition,
                    Remark = x.Remark,
                    Id = x.Id,
                    DocumentId = x.DocumentId,
                    Title = x.Title,
                    IsUploaded = x.IsUploaded,
                    CoverImageFile = x.CoverImageFile,
                    Summary = x.Summary,
                    IsDocumentFileUploaded = x.IsDocumentFileUploaded,
                    CompanyId = x.CompanyId,
                    SeriesName = x.SeriesName,
                    SeriesNumber = x.SeriesNumber,
                    PublicationNumber = x.PublicationNumber,
                    IssueYear = x.IssueYear,
                    PlaceOfPublication = x.PlaceOfPublication,
                    OtherPublisher = x.OtherPublisher,
                    NumberOfPages = x.NumberOfPages,
                    Language = x.Language,
                    Annotation = x.Annotation,
                    DocumentType = x.DocumentType
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog
        /// </returns>
        public LibraryCatalogDTO GetLibraryCatalog(long id, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.Id == id && x.CompanyId == companyId && !x.MarkDeleted).Select(x => new LibraryCatalogDTO
                {
                    Id = x.Id,
                    DocumentId = x.DocumentId,
                    UniqueId = x.UniqueId,
                    Title = x.Title,
                    Edition = x.Edition,
                    PublicationDate = x.PublicationDate,
                    Isbn = x.Isbn,
                    Publisher = x.Publisher,
                    DocumentType = x.DocumentType,
                    Summary = x.Summary,
                    Remark = x.Remark,
                    CoverImageFile = x.CoverImageFile,
                    IsUploaded = x.IsUploaded,
                    SeriesName = x.SeriesName,
                    SeriesNumber = x.SeriesNumber,
                    PublicationNumber = x.PublicationNumber,
                    IssueYear = x.IssueYear,
                    OtherPublisher = x.OtherPublisher,
                    PlaceOfPublication = x.PlaceOfPublication,
                    NumberOfPages = x.NumberOfPages,
                    Language = x.Language,
                    Annotation = x.Annotation,
                    FileName = x.FileName,
                    FileLocation = x.FileLocation,
                    IsDocumentFileUploaded = x.IsDocumentFileUploaded,
                    Timestamp = x.Timestamp
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the library catalog identifier.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bibisCode">The bibis code.</param>
        /// <returns>
        /// Returns library catalog Id
        /// </returns>
        public LibraryCatalogDTO GetLibraryCatalog(string title, string isbn, string publisher, int companyId, string bibisCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return !string.IsNullOrWhiteSpace(bibisCode)
                    ? ctx.LibraryCatalogs.Where(x => !x.MarkDeleted && !x.DocumentId.Equals(null) && x.BibisCode == bibisCode && x.CompanyId == companyId).Select(x => new LibraryCatalogDTO
                    {
                        Id = x.Id,
                        DocumentId = x.DocumentId,
                        UniqueId = x.UniqueId,
                        CoverImageFile = x.CoverImageFile,
                        FileLocation = x.FileLocation
                    }).FirstOrDefault()
                    : ctx.LibraryCatalogs.Where(x => !x.MarkDeleted && !x.DocumentId.Equals(null) && x.CompanyId == companyId && x.Isbn.Equals(isbn) && x.Publisher.Equals(publisher, StringComparison.OrdinalIgnoreCase) && x.Title.Equals(title, StringComparison.OrdinalIgnoreCase)).Select(x => new LibraryCatalogDTO
                    {
                        Id = x.Id,
                        DocumentId = x.DocumentId,
                        UniqueId = x.UniqueId,
                        CoverImageFile = x.CoverImageFile,
                        FileLocation = x.FileLocation
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the library catalog cover detail.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the library catalog detail.
        /// </returns>
        public LibraryCatalogDTO GetLibraryCatalogCoverDetail(string documentId, int? companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.LibraryCatalogs.Where(x => x.DocumentId == documentId && !x.MarkDeleted);
                if (companyId.HasValue && companyId.Value > 0)
                {
                    query = query.Where(x => x.CompanyId == companyId.Value);
                }
                return query.Select(x => new LibraryCatalogDTO
                {
                    CoverImageFile = x.CoverImageFile,
                    Publisher = x.Publisher
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the document catalog cover image by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return the file name</returns>
        public string GetCatalogDocumentCoverImageByCatalogId(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(item => item.Id == id).Select(item => item.CoverImageFile).FirstOrDefault();
            }
        }

        /// <summary>
        /// Adds the specified library catalog.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <returns>
        /// Returns catalog id
        /// </returns>
        public long? Add(LibraryCatalog libraryCatalog)
        {
            if (libraryCatalog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    libraryCatalog.Timestamp = DateTime.Now;
                    ctx.LibraryCatalogs.Add(libraryCatalog);
                    ctx.SaveChanges();
                    return libraryCatalog.Id;
                }
            }
            return null;
        }

        /// <summary>
        /// Updates the specified library catalog.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Update(LibraryCatalog libraryCatalog)
        {
            if (libraryCatalog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.Id == libraryCatalog.Id && x.CompanyId == libraryCatalog.CompanyId && !x.MarkDeleted);
                    if (catalog != null)
                    {
                        catalog.Title = libraryCatalog.Title;
                        catalog.Edition = libraryCatalog.Edition;
                        catalog.PublicationDate = libraryCatalog.PublicationDate;
                        catalog.Isbn = libraryCatalog.Isbn;
                        catalog.DocumentType = libraryCatalog.DocumentType;
                        catalog.Summary = libraryCatalog.Summary;
                        catalog.Remark = libraryCatalog.Remark;
                        catalog.Publisher = libraryCatalog.Publisher;
                        catalog.SeriesName = libraryCatalog.SeriesName;
                        catalog.SeriesNumber = libraryCatalog.SeriesNumber;
                        catalog.PublicationNumber = libraryCatalog.PublicationNumber;
                        catalog.IssueYear = libraryCatalog.IssueYear;
                        catalog.OtherPublisher = libraryCatalog.OtherPublisher;
                        catalog.PlaceOfPublication = libraryCatalog.PlaceOfPublication;
                        catalog.NumberOfPages = libraryCatalog.NumberOfPages;
                        catalog.Language = libraryCatalog.Language;
                        catalog.Annotation = libraryCatalog.Annotation;
                        catalog.FileName = libraryCatalog.FileName;
                        catalog.FileLocation = libraryCatalog.FileLocation;
                        catalog.IsDocumentFileUploaded = libraryCatalog.IsDocumentFileUploaded;
                        catalog.Timestamp = DateTime.Now;
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Updates the cover image.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        public void UpdateCoverImage(LibraryCatalog libraryCatalog)
        {
            if (libraryCatalog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.Id == libraryCatalog.Id && x.CompanyId == libraryCatalog.CompanyId && !x.MarkDeleted);
                    if (catalog != null)
                    {
                        catalog.CoverImageFile = libraryCatalog.CoverImageFile;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the upload status.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        public void UpdateUploadStatus(LibraryCatalog libraryCatalog)
        {
            if (libraryCatalog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.Id == libraryCatalog.Id && x.CompanyId == libraryCatalog.CompanyId && !x.MarkDeleted);
                    if (catalog != null)
                    {
                        catalog.DocumentId = libraryCatalog.DocumentId;
                        catalog.IsUploaded = libraryCatalog.IsUploaded;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether the specified identifier is accessible.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified identifier is accessible; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessible(long id, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Count(x => x.Id == id && x.CompanyId == companyId && !x.MarkDeleted) > 0;
            }
        }

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalogs = ctx.LibraryCatalogs.Where(x => companyIds.Contains(x.CompanyId)).Select(x => x).ToList();
                    foreach (var catalog in catalogs)
                    {
                        var libraryCatalogLogs = ctx.LibraryCatalogLogs.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        ctx.LibraryCatalogLogs.RemoveRange(libraryCatalogLogs);

                        var libraryCatalogAuthors = ctx.LibraryCatalogAuthors.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogAuthors.Count > 0)
                        {
                            ctx.LibraryCatalogAuthors.RemoveRange(libraryCatalogAuthors);
                        }

                        var libraryCatalogInformation = ctx.LibraryCatalogInformations.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogInformation.Count > 0)
                        {
                            ctx.LibraryCatalogInformations.RemoveRange(libraryCatalogInformation);
                        }

                        var libraryCatalogKeywords = ctx.LibraryCatalogKeywords.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogKeywords.Count > 0)
                        {
                            ctx.LibraryCatalogKeywords.RemoveRange(libraryCatalogKeywords);
                        }

                        var libraryCatalogUrl = ctx.LibraryCatalogUrls.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogUrl.Count > 0)
                        {
                            ctx.LibraryCatalogUrls.RemoveRange(libraryCatalogUrl);
                        }

                        var libraryCatalogLawAreas = ctx.LibraryCatalogLawAreas.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogLawAreas.Count > 0)
                        {
                            ctx.LibraryCatalogLawAreas.RemoveRange(libraryCatalogLawAreas);
                        }

                        var libraryCatalogTopics = ctx.LibraryCatalogTopicMappings.Where(x => x.LibraryCatalogId == catalog.Id).Select(x => x).ToList();
                        if (libraryCatalogTopics.Count > 0)
                        {
                            ctx.LibraryCatalogTopicMappings.RemoveRange(libraryCatalogTopics);
                        }

                        ctx.LibraryCatalogs.Remove(catalog);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the library catalog ids associated with document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dictionary of documentId and associated catalog id.
        /// </returns>
        public IDictionary<string, long> GetLibraryCatalogIds(ICollection<string> documentIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => documentIds.Contains(x.DocumentId) && x.CompanyId == companyId && !x.MarkDeleted).ToDictionary(x => x.DocumentId, x => x.Id);
            }
        }

        /// <summary>
        /// Gets the library catalog ids.
        /// </summary>
        /// <returns>
        /// Returns the library catalog ids.
        /// </returns>
        public ICollection<long> GetLibraryCatalogIds(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.CompanyId == companyId && x.DocumentId.Equals(null) && !x.MarkDeleted).Select(x => x.Id).ToList();
            }
        }

        /// <summary>
        /// Deletes the library catalog by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteByDocumentId(string documentId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.DocumentId == documentId && x.CompanyId == companyId && !x.MarkDeleted);
                if (catalog != null)
                {
                    catalog.MarkDeleted = true;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the cover image files name by document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns cover image files name by document ids.
        /// </returns>
        public ICollection<string> GetCoverImageFilesNameByDocumentIds(ICollection<string> documentIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.CompanyId == companyId && !x.MarkDeleted && documentIds.Contains(x.DocumentId)).Select(x => x.CoverImageFile).ToList();
            }
        }

        /// <summary>
        /// Gets the library catalogs ids.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return catalog Id</returns>
        public ICollection<long> GetLibraryCatalogsIds(long catalogId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.CompanyId == companyId && !x.MarkDeleted && x.Id != catalogId).Select(x => x.Id).ToList();
            }
        }

        /// <summary>
        /// Gets the check in document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkIn document ids
        /// </returns>
        public ICollection<string> GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentIds = ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci })
                    .Where(x => x.libaryCatalogInfo.BorrowedByUserId.Equals(null) && !x.libaryCatalog.MarkDeleted && !x.libaryCatalog.DocumentId.Equals(null) && x.libaryCatalog.CompanyId == companyId);
                if (excludeDepotCatalogMaterial)
                {
                    documentIds = documentIds.Where(x => !x.libaryCatalogInfo.Depot);
                }
                return documentIds.Select(x => x.libaryCatalog.DocumentId).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the checkout book document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkout document ids
        /// </returns>
        public DataSet GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("Select S.DocumentId from(");
                sqlQuery.Append("select DocumentId, ");
                sqlQuery.Append("(select count(*) from LibraryCatalogInformation where LibraryCatalogId in (select top 1 id from LibraryCatalog where DocumentId = M.DocumentId and MarkDeleted <> 1) and BorrowedByUserId is null ");
                if (excludeDepotCatalogMaterial)
                {
                    sqlQuery.Append("and Depot <> 1 ");
                }
                sqlQuery.Append(") As AvailableCount from(select distinct  LC.DocumentId from LibraryCatalog LC ");
                sqlQuery.Append("inner join LibraryCatalogInformation LCI on LC.Id = LCI.LibraryCatalogId ");
                sqlQuery.Append("where LC.CompanyId = @companyId and LCI.BorrowedByUserId is not null and LC.DocumentId is not null ");
                sqlQuery.Append("and LC.MarkDeleted <> 1 ");
                sqlQuery.Append(")M )s where s.AvailableCount < 1 Union ");
                sqlQuery.Append("select DocumentId from LibraryCatalog where CompanyId =@companyId and DocumentId is not null and MarkDeleted<> 1 and Id not in (select LibraryCatalogId from LibraryCatalogInformation) ");
                objDb.AddParameter("@companyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        public void UpdateDocumentId(string oldDocumentId, string newDocumentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentData = ctx.LibraryCatalogs.Where(c => c.DocumentId == oldDocumentId).ToList();
                if (documentData.Count > 0)
                {
                    foreach (var data in documentData)
                    {
                        data.DocumentId = newDocumentId;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the library catalog details.
        /// </returns>
        public ICollection<LibraryCatalogDTO> GetLibraryCatalogDetails(int companyId, ICollection<string> documentIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.GroupJoin(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { lc, lci }).SelectMany(x => x.lci.DefaultIfEmpty(), (libraryCatalog, libraryCatalogInfo) => new { libraryCatalog, libraryCatalogInfo }).Where(x => documentIds.Contains(x.libraryCatalog.lc.DocumentId) && x.libraryCatalog.lc.CompanyId == companyId && !x.libraryCatalog.lc.MarkDeleted && x.libraryCatalog.lc.IsUploaded).Select(x => new LibraryCatalogDTO
                {
                    Id = x.libraryCatalog.lc.Id,
                    Title = x.libraryCatalog.lc.Title,
                    Publisher = x.libraryCatalog.lc.Publisher,
                    Isbn = x.libraryCatalog.lc.Isbn,
                    PublicationDate = x.libraryCatalog.lc.PublicationDate,
                    DocumentType = x.libraryCatalog.lc.DocumentType,
                    SeriesName = x.libraryCatalog.lc.SeriesName,
                    SeriesNumber = x.libraryCatalog.lc.SeriesNumber,
                    OtherPublisher = x.libraryCatalog.lc.OtherPublisher,
                    IssueYear = x.libraryCatalog.lc.IssueYear,
                    LibraryCatalogInformation = new LibraryCatalogInformationDTO
                    {
                        Location = x.libraryCatalogInfo.Location,
                        BookCode = x.libraryCatalogInfo.BookCode,
                        BorrowedByUserId = x.libraryCatalogInfo.BorrowedByUserId,
                        BorrowedOn = x.libraryCatalogInfo.BorrowedOn,
                        Place = x.libraryCatalogInfo.Place,
                        Depot = !x.libraryCatalogInfo.Depot.Equals(null) && x.libraryCatalogInfo.Depot,
                        PlaceCode = x.libraryCatalogInfo.PlaceCode,
                        UserName = ctx.AppUsers.Where(user => user.UserID == x.libraryCatalogInfo.BorrowedByUserId).Select(user => new { user.FullName }).FirstOrDefault().FullName
                    }
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the homepage catalog details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns collection of homepage catalog.
        /// </returns>
        public ICollection<LibraryCatalogDTO> GetHomepageCatalogDetails(int companyId, ICollection<string> documentIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => documentIds.Contains(x.DocumentId) && x.CompanyId == companyId && !x.MarkDeleted).Select(x => new LibraryCatalogDTO
                {
                    DocumentId = x.DocumentId,
                    Title = x.Title,
                    Publisher = x.Publisher,
                    DocumentType = x.DocumentType
                }).ToList();
            }
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        public void RemoveFile(LibraryCatalog libraryCatalog)
        {
            if (libraryCatalog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.Id == libraryCatalog.Id && x.CompanyId == libraryCatalog.CompanyId && !x.MarkDeleted);
                    if (catalog != null)
                    {
                        catalog.FileName = null;
                        catalog.FileLocation = null;
                        catalog.IsDocumentFileUploaded = false;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the library catalog details by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the library catalog details.
        /// </returns>
        public LibraryCatalogDTO GetLibraryCatalogDetailsByDocumentId(string documentId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.DocumentId == documentId && x.CompanyId == companyId && !x.MarkDeleted).Select(x => new LibraryCatalogDTO
                {
                    Id = x.Id,
                    FileLocation = x.FileLocation
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the library catalog document identifier.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        public void UpdateLibraryCatalogDocumentId(long catalogId, string documentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var catalog = ctx.LibraryCatalogs.FirstOrDefault(x => x.Id == catalogId && !x.MarkDeleted);
                if (catalog != null)
                {
                    catalog.DocumentId = documentId;
                    catalog.Timestamp = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the unprocessed catalog documents.
        /// </summary>
        /// <param name="catalogIds">The catalog ids.</param>
        public void DeleteUnprocessedCatalogDocuments(ICollection<long> catalogIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var catalogs = ctx.LibraryCatalogs.Where(x => catalogIds.Contains(x.Id)).ToList();
                if (catalogs.Count > 0)
                {
                    foreach (var catalog in catalogs)
                    {
                        catalog.MarkDeleted = true;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the company ids for unprocessed catalogs.
        /// </summary>
        /// <returns>
        /// Returns the company ids for unprocessed catalogs.
        /// </returns>
        public ICollection<int> GetCompanyIdsForUnprocessedCatalogs()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Where(x => x.DocumentId.Equals(null) && !x.MarkDeleted).Select(x => x.CompanyId).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the catalog ids for unprocessed catalogs.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the catalog ids for unprocessed catalogs
        /// </returns>
        public ICollection<long> GetCatalogIdsForUnprocessedCatalogs(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var deletionDate = DateTime.Now.AddDays(-15);
                return ctx.LibraryCatalogs.Where(x => x.CompanyId == companyId && x.DocumentId.Equals(null) && !x.MarkDeleted && (x.Timestamp.Equals(null) || (x.Timestamp != null && x.Timestamp < deletionDate))).Select(x => x.Id).ToList();
            }
        }

        #endregion
    }
}
