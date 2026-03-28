using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Access rights detail repository class
    /// </summary>
    public class AccessRightsDetailRepository : RepositoryBase, IAccessRightsDetailRepository
    {
        #region methods

        /// <summary>
        /// Gets the invoice report data as per page size.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns invoices as per given page size.
        /// </returns>
        public ICollection<AccessRightDetailDTO> GetInvoiceReportData(int? startOffset, int? pageSize)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var invoiceDetail = from ar in ctx.AccessRightsDetails
                                     join company in ctx.Companies on ar.CompID equals company.CompID
                                     join companyPublisher in ctx.Publishers on ar.PublisherID equals companyPublisher.ID into publisherCompany
                                     from publisher in publisherCompany.DefaultIfEmpty()
                                     where company.MarkDeleted != "Y" && !(ar.InvoicingMethod == null || ar.InvoicingMethod == string.Empty) && ar.UserID == null && (company.PilotType == null || company.PilotType == string.Empty)
                                     orderby company.Name, publisher.Name
                                     select new AccessRightDetailDTO { CompanyName = company.Name, InvoicingMethod = ar.InvoicingMethod, PublisherName = publisher.Name };
                return startOffset.HasValue && pageSize.HasValue
                    ? invoiceDetail.Skip((int)startOffset).Take((int)pageSize).ToList()
                    : invoiceDetail.ToList();
            }
        }

        /// <summary>
        /// Gets the invoice report count.
        /// </summary>
        /// <returns>
        /// Returns  total number of invoice report item
        /// </returns>
        public int GetInvoiceReportCount()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from ar in ctx.AccessRightsDetails
                        join company in ctx.Companies on ar.CompID equals company.CompID
                        join companypublisher in ctx.Publishers on ar.PublisherID equals companypublisher.ID into publishercompany
                        from publisher in publishercompany.DefaultIfEmpty()
                        where !company.MarkDeleted.Contains("Y") && !string.IsNullOrEmpty(ar.InvoicingMethod) && ar.UserID == null && company.PilotType == null
                        select new AccessRightDetailDTO { CompanyName = company.Name }).Count();
            }
        }

        /// <summary>
        /// Gets the invoice by publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publisher invoice deatils
        /// </returns>
        public ICollection<AccessRightDetailDTO> GetPublishersInvoiceByCompany(int companyId, ICollection<int> publishers)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsDetails.Where(p => publishers.Contains(p.PublisherID) && p.CompID == companyId && p.UserID == null).Select(p => new AccessRightDetailDTO
                {
                    InvoicingMethod = p.InvoicingMethod,
                    Remarks = p.Remarks,
                    ContactEmailAddress = p.ContactEmailAddress,
                    PublisherID = p.PublisherID
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the publishers invoice by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publisher invoice deatils
        /// </returns>
        public ICollection<AccessRightDetailDTO> GetPublishersInvoiceByUser(int id, int companyId, ICollection<int> publishers)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsDetails.Where(p => publishers.Contains(p.PublisherID) && p.CompID == companyId && p.UserID == id).Select(p => new AccessRightDetailDTO
                {
                    Remarks = p.Remarks,
                    PublisherID = p.PublisherID
                }).ToList();
            }
        }

        /// <summary>
        /// Removes the invoice.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="selectedPublisherIds">The selected publisher ids.</param>
        public void RemoveInvoice(int? userId, int companyId, ICollection<int> publisherIds, ICollection<int> selectedPublisherIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.AccessRightsDetails.Where(x => x.CompID == companyId);
                query = userId.HasValue ? query.Where(x => x.UserID == userId.Value) : query.Where(x => x.UserID.Equals(null));
                query = publisherIds != null && publisherIds.Count > 0
                    ? query.Where(x => selectedPublisherIds.Contains(x.PublisherID) && !publisherIds.Contains(x.PublisherID))
                    : query.Where(x => selectedPublisherIds.Contains(x.PublisherID));
                var invoiceDetails = query.ToList();
                if (invoiceDetails.HasItem())
                {
                    foreach (var item in invoiceDetails)
                    {
                        ctx.AccessRightsDetails.Remove(item);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the specified access right detail.
        /// </summary>
        /// <param name="accessRightDetail">The access right detail.</param>
        public void Add(AccessRightsDetail accessRightDetail)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.AccessRightsDetails.Add(accessRightDetail);
                ctx.SaveChanges();
            }
        }


        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="publisherInvoice">The publisher invoice.</param>
        public void UpdateInvoice(int? userId, int companyId, int publisherId, AccessRightsDetail publisherInvoice)
        {
            if (publisherInvoice != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var invoiceDetails = userId.HasValue ? ctx.AccessRightsDetails.FirstOrDefault(p => p.CompID == companyId && p.UserID == userId.Value && p.PublisherID == publisherId) : ctx.AccessRightsDetails.FirstOrDefault(p => p.CompID == companyId && p.UserID.Equals(null) && p.PublisherID == publisherId);
                    if (invoiceDetails != null)
                    {
                        invoiceDetails.Remarks = publisherInvoice.Remarks;
                        invoiceDetails.ContactEmailAddress = publisherInvoice.ContactEmailAddress;
                        if (!userId.HasValue)
                        {
                            invoiceDetails.InvoicingMethod = publisherInvoice.InvoicingMethod;
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Checks the access rights details by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns row count
        /// </returns>
        public int CheckAccessRightsDetailsByUser(int id, int publisherId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsDetails.Count(p => p.PublisherID == publisherId && p.CompID == companyId && p.UserID.Value == id);
            }
        }

        /// <summary>
        /// Checks the access rights details by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns row count
        /// </returns>
        public int CheckAccessRightsDetailsByCompany(int id, int publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsDetails.Count(p => p.PublisherID == publisherId && p.CompID == id && p.UserID.Equals(null));
            }
        }

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        public string GetContactEmailAddress(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsDetails.Join(ctx.Publishers, accessRightsDetail => accessRightsDetail.PublisherID, publisher => publisher.ID, (accessRightsDetail, publisher) => new { AccessRightsDetail = accessRightsDetail, Publisher = publisher }).Where(x => x.Publisher.Name == Core.Common.Constants.PublisherName.Praktizijnsbibliotheek && x.AccessRightsDetail.CompID == companyId).Select(x => x.AccessRightsDetail.ContactEmailAddress).FirstOrDefault();
            }
        }

        #endregion
    }
}
