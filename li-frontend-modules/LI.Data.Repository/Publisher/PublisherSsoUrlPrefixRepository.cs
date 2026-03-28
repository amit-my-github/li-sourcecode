using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher sso URL prefix repository class
    /// </summary>
    public class PublisherSsoUrlPrefixRepository : RepositoryBase, IPublisherSsoUrlPrefixRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso URL prefix list.
        /// </summary>
        /// <param name="ssoIds">The sso ids.</param>
        /// <returns>
        /// Returns url prefix list
        /// </returns>
        public ICollection<PublisherSSOURLPrefix> GetPublisherSsoUrlPrefixList(List<long> ssoIds)
        {
            List<PublisherSSOURLPrefix> publisherSsoPrefixList = null;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (ssoIds.Count > 0)
                {
                    publisherSsoPrefixList = ctx.PublisherSSOURLPrefixes.Where(x => ssoIds.Contains(x.SSOID)).ToList();
                }
            }
            return publisherSsoPrefixList;
        }

        /// <summary>
        /// Deletes the URL prefix by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var ssoUrlPrefix = ctx.PublisherSSOURLPrefixes.Where(item => item.SSOID == ssoId).ToList();
                if (ssoUrlPrefix.Count <= 0) return;
                foreach (var publisherssoUrlPrefix in ssoUrlPrefix)
                {
                    ctx.PublisherSSOURLPrefixes.Remove(publisherssoUrlPrefix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the sso URL prefix by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Publisher ssourl prefixes.
        /// </returns>
        public ICollection<PublisherSSOURLPrefix> GetSsoUrlPrefixBySsoId(long ssoId)
        {
            var publisherSsoPrefixList = new List<PublisherSSOURLPrefix>();
            if (ssoId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var publisherSsoPrefixes = ctx.PublisherSSOURLPrefixes.Where(c => c.SSOID == ssoId).ToList();
                    publisherSsoPrefixList.AddRange(publisherSsoPrefixes);
                }
            }
            return publisherSsoPrefixList;
        }

        /// <summary>
        /// Adds the publisher sso prefixes.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        public void Add(List<PublisherSSOURLPrefix> urlPrefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (urlPrefix.Count > 0)
                {
                    foreach (var sso in urlPrefix)
                    {
                        var ssoData = sso;
                        if (sso.SSOID > 0)
                        {
                            ctx.PublisherSSOURLPrefixes.Add(ssoData);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether URL prefix exist.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>returns true if url prefix is true otherwise false.</returns>
        public bool IsUrlPrefixExist(List<PublisherSSOURLPrefix> urlPrefix)
        {
            var isExist = false;
            List<PublisherSSOUrlPrefixDTO> lst = null;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var publisherSsoUrlPrefix in urlPrefix)
                {
                    lst = publisherSsoUrlPrefix.SSOID == 0 ? (from ps in ctx.PublisherSSOURLPrefixes join ss in ctx.SSODetails on ps.SSOID equals ss.ID where ps.DocURLPrefix == publisherSsoUrlPrefix.DocURLPrefix select new PublisherSSOUrlPrefixDTO { ID = ps.ID }).ToList() : (from ps in ctx.PublisherSSOURLPrefixes join ss in ctx.SSODetails on ps.SSOID equals ss.ID where ps.DocURLPrefix == publisherSsoUrlPrefix.DocURLPrefix && ps.SSOID != publisherSsoUrlPrefix.SSOID select new PublisherSSOUrlPrefixDTO { ID = ps.ID }).ToList();
                }
                if (lst != null && lst.Count > 0)
                {
                    isExist = true;
                }
                return isExist;
            }
        }

        #endregion
    }
}
