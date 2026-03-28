using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Custom link manager class
    /// </summary>
    public class HomepageTemplateCustomLinkManager : BusinessBase, IHomepageTemplateCustomLinkManager
    {
        #region Member variables

        /// <summary>
        /// The custom link repository
        /// </summary>
        private readonly IHomepageTemplateCustomLinkRepository _customLinkRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateCustomLinkManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        public HomepageTemplateCustomLinkManager(string subSiteCode, IHomepageTemplateCustomLinkRepository customLinkRepository)
        {
            _customLinkRepository = customLinkRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after saving/update the custom link</returns>
        public string Save(CustomLinkTemplateRequest customLinkRequest)
        {
            if (customLinkRequest != null)
            {
                if (_customLinkRepository.GetCountByTemplateId(customLinkRequest.HomepageTemplateId) < ConfigurationParameter.MaximumCustomLinksOnHomepage)
                {
                    var customLinks = Mapper.Map<CustomLinkTemplateRequest, HomepageTemplateCustomLink>(customLinkRequest);
                    _customLinkRepository.Save(customLinks);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.CustomLinkMaximumLimitReached;
            }
            return null;
        }
      
        /// <summary>
        /// Gets the homepage template custom list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        public ICollection<HomepageTemplateCustomLinkResponse> GetCustomLinks(int? homepageTemplateId)
        {
            var response = new List<HomepageTemplateCustomLinkResponse>();
            var rssCustomLinkItems = _customLinkRepository.GetCustomLinks(homepageTemplateId);
            if (rssCustomLinkItems != null && rssCustomLinkItems.Count > 0)
            {
                response.AddRange(rssCustomLinkItems.Select(customLinkItem => new HomepageTemplateCustomLinkResponse { Id = customLinkItem.Id, HomepageTemplateId = customLinkItem.HomepageTemplateId, Name = customLinkItem.Name }).OrderBy(a => a.Name));
            }
            return response;
        }

        /// <summary>
        /// Deletes the homepage template custom link.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        public string Delete(CustomLinkTemplateRequest requestData)
        {
            if (requestData != null)
            { 
                _customLinkRepository.Delete(requestData.Id);
                return ResponseStatus.Success;
            }
            return null;
        }

        #endregion

    }
}
