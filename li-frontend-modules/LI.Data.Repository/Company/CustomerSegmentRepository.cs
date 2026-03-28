using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{

    /// <summary>
    /// The customer segment repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ICustomerSegmentRepository" />
    public class CustomerSegmentRepository : RepositoryBase, ICustomerSegmentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns>Returns customer segments data.</returns>
        public ICollection<CustomerSegmentDTO> GetCustomerSegment()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegments.Join(ctx.CustomerSegmentUnits, cs => cs.CustomerSegmentUnitId, csu => csu.Id, (cs, csu) => new CustomerSegmentDTO { Name = cs.Name, Id = cs.Id, CustomerSegmentUnitId = csu.Id, CustomerSegmentUnitName = csu.Name }).OrderBy(x => x.CustomerSegmentUnitId).ThenBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the customer segment detail.
        /// </summary>
        /// <returns>Returns customer segment detail.</returns>
        public CustomerSegmentDTO GetCustomerSegment(long segmentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegments.Join(ctx.CustomerSegmentUnits, cs => cs.CustomerSegmentUnitId, csu => csu.Id, (cs, csu) => new { CustomerSegment = cs, CustomerSegmentUnit = csu }).Where(x => x.CustomerSegment.Id == segmentId).Select(x => new CustomerSegmentDTO { Name = x.CustomerSegment.Name, CustomerSegmentUnitName = x.CustomerSegmentUnit.Name }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <returns></returns>
        public ICollection<Entity.CustomerSegment> GetCustomerSegments()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegments.Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Gets the customer segment of company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Customer segment dto
        /// </returns>
        public CustomerSegmentDTO GetCustomerSegmentOfCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegments
                    .Join(ctx.CustomerSegmentUnits, cs => cs.CustomerSegmentUnitId, csu => csu.Id, (cs, csu) => new {CustomerSegment = cs, CustomerSegmentUnit = csu})
                    .Join(ctx.Companies, ccs => ccs.CustomerSegment.Id, com => com.CustomerSegmentId, (ccs, com) => new {CombinedCustomerSegment = ccs,  Company = com})
                    .Where(item => item.Company.CompID == companyId)
                    .Select(item => new CustomerSegmentDTO
                    {
                        CustomerSegmentUnitName = item.CombinedCustomerSegment.CustomerSegmentUnit.Name,
                        Name = item.CombinedCustomerSegment.CustomerSegment.Name
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the customer segment names.
        /// </summary>
        /// <param name="segmentIds">The segment ids.</param>
        /// <returns>
        /// Returns customer segment names
        /// </returns>
        public ICollection<string> GetCustomerSegmentNames(ICollection<long> segmentIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSegments.Where(x => segmentIds.Contains(x.Id)).Select(x => x.Name).Distinct().ToList();
            }
        }

        #endregion
    }
}


