using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog repository topic class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogTopicRepository" />
    public class LibraryCatalogTopicRepository : RepositoryBase, ILibraryCatalogTopicRepository
    {
        #region Methods

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the topics 
        /// </returns>
        public ICollection<string> GetTopics(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogTopics.Where(x => x.CompanyId == companyId).OrderBy(x => x.Topic).Select(x => x.Topic).ToList();
            }
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics
        /// </returns>
        public ICollection<LibraryCatalogTopicDTO> GetTopics(int startOffset, int pageSize, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogTopics.Where(item => item.CompanyId == companyId).Select(item => new LibraryCatalogTopicDTO
                {
                    Id = item.Id,
                    Topic = item.Topic,
                    CompanyId = item.CompanyId
                }).OrderByDescending(c => c.Id).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>Returns the topics</returns>
        public ICollection<LibraryCatalogTopicMappingDTO> GetTopics(long catalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogTopicMappings.Where(x => x.LibraryCatalogId == catalogId).Select(x => new LibraryCatalogTopicMappingDTO { Id = x.Id, Topic = x.Topic }).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopic">The library catalog topic.</param>
        public void Add(LibraryCatalogTopic libraryCatalogTopic)
        {
            if (libraryCatalogTopic != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogTopics.Add(libraryCatalogTopic);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the specified library catalog topics.
        /// </summary>
        /// <param name="libraryCatalogTopics">The library catalog topics.</param>
        public void Add(ICollection<LibraryCatalogTopicMapping> libraryCatalogTopics)
        {
            if (libraryCatalogTopics != null && libraryCatalogTopics.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogTopicMappings.AddRange(libraryCatalogTopics);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the specified library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopic">The library catalog topic.</param>
        /// <returns>
        /// Returns true if the topic value is updated.
        /// </returns>
        public bool Update(LibraryCatalogTopic libraryCatalogTopic)
        {
            if (libraryCatalogTopic != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    if (libraryCatalogTopic.Id > 0)
                    {
                        var catalogTopic = ctx.LibraryCatalogTopics.FirstOrDefault(x => x.Id == libraryCatalogTopic.Id && x.CompanyId == libraryCatalogTopic.CompanyId);
                        if (catalogTopic != null)
                        {
                            catalogTopic.Topic = libraryCatalogTopic.Topic;
                            catalogTopic.AddedOn = libraryCatalogTopic.AddedOn;
                        }
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Deletes the topic for specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Delete(int id, int companyId)
        {
            if (id > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryCatalogTopic = ctx.LibraryCatalogTopics.FirstOrDefault(x => x.Id == id && x.CompanyId == companyId);
                    if (libraryCatalogTopic != null)
                    {
                        ctx.LibraryCatalogTopics.Remove(libraryCatalogTopic);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        public void Delete(ICollection<long> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryCatalogTopics = ctx.LibraryCatalogTopicMappings.Where(x => ids.Contains(x.Id)).ToList();
                    if (libraryCatalogTopics.Count > 0)
                    {
                        ctx.LibraryCatalogTopicMappings.RemoveRange(libraryCatalogTopics);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the total topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns total topics
        /// </returns>
        public int GetTotalTopics(int companyId)
        {   using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogTopics.Count(x => x.CompanyId == companyId);
            }
        }

        /// <summary>
        /// Determines whether the topic exists for the specified topic name.
        /// </summary>
        /// <param name="topicName">Name of the topic.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// <c>true</c> if topic exists for the specified topic name; otherwise, <c>false</c>.
        /// </returns>
        public bool IsTopicExist(string topicName, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogTopics.Count(c => c.Topic.Equals(topicName) && c.CompanyId == companyId) > 0;
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            if (companyIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryCatalogTopic = ctx.LibraryCatalogTopics.Where(x => companyIds.Contains(x.CompanyId)).ToList();
                    if (libraryCatalogTopic.Count > 0)
                    {
                        ctx.LibraryCatalogTopics.RemoveRange(libraryCatalogTopic);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
