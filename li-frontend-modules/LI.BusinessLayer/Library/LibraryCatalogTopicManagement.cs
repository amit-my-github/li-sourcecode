using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Library;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library Catalog Topic Management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogTopicManagement" />
    public class LibraryCatalogTopicManagement : BusinessBase, ILibraryCatalogTopicManagement
    {
        #region Member variables

        /// <summary>
        /// The library catalog topic repository
        /// </summary>
        private readonly ILibraryCatalogTopicRepository _libraryCatalogTopicRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogTopicManagement"/> class.
        /// </summary>
        /// <param name="libraryCatalogTopicRepository">The library catalog topic repository.</param>
        public LibraryCatalogTopicManagement(ILibraryCatalogTopicRepository libraryCatalogTopicRepository)
        {
            _libraryCatalogTopicRepository = libraryCatalogTopicRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopicRequest">The library catalog topic request.</param>
        /// <returns>
        /// Returns the response after saving the topic.
        /// </returns>
        public string SaveLibraryCatalogTopic(LibraryCatalogTopicRequest libraryCatalogTopicRequest)
        {
            var responseStatus = ResponseStatus.NotFound;
            if (libraryCatalogTopicRequest != null)
            {
                if (_libraryCatalogTopicRepository.IsTopicExist(libraryCatalogTopicRequest.Topic, libraryCatalogTopicRequest.CompanyId))
                {
                    return ResponseStatus.AlreadyExist;
                }
                var libraryCatalogTopic = Mapper.Map<LibraryCatalogTopicRequest, Data.Entity.LibraryCatalogTopic>(libraryCatalogTopicRequest);
                libraryCatalogTopic.AddedOn = DateTime.Now;
                if (libraryCatalogTopicRequest.TopicId > 0 )
                {
                    var isLibraryCatalogTopicUpdated = _libraryCatalogTopicRepository.Update(libraryCatalogTopic);
                    if (!isLibraryCatalogTopicUpdated)
                    {
                        return responseStatus;
                    }
                }
                else
                {
                    _libraryCatalogTopicRepository.Add(libraryCatalogTopic);
                }
                responseStatus = ResponseStatus.Success;
            }
            return responseStatus;
        }

        /// <summary>
        /// Deletes the library catalog topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the response after deleting the topic.
        /// </returns>
        public string DeleteLibraryCatalogTopic(int id, int companyId)
        {
            var responseStatus = ResponseStatus.NotFound;
            if (id > 0 && companyId > 0)
            {
                _libraryCatalogTopicRepository.Delete(id, companyId);
                responseStatus = ResponseStatus.Success;
            }
            return responseStatus;
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics.
        /// </returns>
        public LibraryCatalogTopicResponse GetTopics(int startOffset, int companyId)
        {
            var response = new LibraryCatalogTopicResponse();
            var topicsData = _libraryCatalogTopicRepository.GetTopics(startOffset, ConfigurationParameter.PageSizeForAdminModule, companyId);
            if (topicsData.HasItem())
            {
                var topics = Mapper.Map<ICollection<LibraryCatalogTopicDTO>, ICollection<LibraryCatalogTopic>>(topicsData);
                response.LibraryCatalogTopic.AddRange(topics);
                response.TotalResult = _libraryCatalogTopicRepository.GetTotalTopics(companyId);
            }
            return response;
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns  topics
        /// </returns>
        public ICollection<string> GetTopics(int companyId)
        {
            var topics = new List<string>();
            if (companyId > 0)
            {
                var topicsData = _libraryCatalogTopicRepository.GetTopics(companyId);
                topics.AddRange(topicsData);
            }
            return topics;
        }

        #endregion
    }
}
