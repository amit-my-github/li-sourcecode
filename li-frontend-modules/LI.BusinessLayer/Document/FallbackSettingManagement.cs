using AutoMapper;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using System;
using System.Text;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Fallback setting management class
    /// </summary>
    public class FallbackSettingManagement : BusinessBase, IFallbackSettingManagement
    {
        #region Member variables

        /// <summary>
        /// The document fallback repository
        /// </summary>
        private readonly IDocumentFallbackRepository _documentFallbackRepository;

        /// <summary>
        /// The fallback cache
        /// </summary>
        private readonly IFallbackCache _fallbackCache;

        /// <summary>
        /// The logeer
        /// </summary>
        private readonly Logging.ILogger _log;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackSettingManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentFallbackRepository">The document fallback repository.</param>
        /// <param name="fallbackCache">The fallback cache.</param>
        /// <param name="log">The log.</param>
        public FallbackSettingManagement(string subSiteCode, IDocumentFallbackRepository documentFallbackRepository, IFallbackCache fallbackCache, Logging.ILogger log)
        {
            _documentFallbackRepository = documentFallbackRepository;
            _fallbackCache = fallbackCache;
            _log = log;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        ///  Deletes the fallback for specified identifier
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns status as success if fallback deleted otherwise not found.</returns>
        public string Delete(long id, int userId)
        {
            if (id > 0)
            {
                var fallbackSetting = _documentFallbackRepository.GetDocumentFallbackById(id);
                if (fallbackSetting != null)
                {
                    _documentFallbackRepository.Delete(id);
                    _fallbackCache.Expire();
                    LogFallbackOnOff(EventType.FallbackSettingOff, userId, fallbackSetting);
                    return ResponseStatus.Success;
                }
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Saves the specified fallback settings.
        /// </summary>
        /// <param name="fallbackSetting">The fallback setting.</param>
        /// <returns>Returns status as success if fallback inserted in db otherwise invalid.</returns>
        public string Save(FallbackSetting fallbackSetting)
        {
            string response = ResponseStatus.NotFound;
            if (fallbackSetting != null)
            {
                var fallbackDetail = Mapper.Map<FallbackSetting, DocumentFallback>(fallbackSetting);
               
                if (_documentFallbackRepository.IsFallbackExist(fallbackDetail.Publisher, fallbackDetail.Source, fallbackSetting.CompanyId ?? 0))
                {
                    response = ResponseStatus.AlreadyExist;
                }
                else
                {
                    fallbackDetail.ActivationDate = DateTime.Now;
                    _documentFallbackRepository.Add(fallbackDetail);
                    _fallbackCache.Expire();
                    response = ResponseStatus.Success;
                    var documentFallback = _documentFallbackRepository.GetDocumentFallbackById(fallbackDetail.Id);
                    LogFallbackOnOff(EventType.FallbackSettingOn, fallbackSetting.UserId, documentFallback);
                }
            }
            return response;
        }

        /// <summary>
        /// Logs the fallback on off.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentFallback">The document fallback.</param>
        private void LogFallbackOnOff(int eventId, int userId, DocumentFallback documentFallback)
        {
            var changeMade = new StringBuilder();
            changeMade.Append("[Publisher: " + documentFallback.Publisher + "]");
            changeMade.Append(string.IsNullOrWhiteSpace(documentFallback.Source) ? "" : ", [SourceName: " + documentFallback.Source + "]");
            changeMade.Append(string.IsNullOrWhiteSpace(documentFallback.PresentationType) ? "" : ", [PresentationType: " + documentFallback.PresentationType + "]");
            var logRequestData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = eventId,
                ChangesMade = changeMade.ToString(),
                ChangesMadeByUserId = userId,
                UserId = userId
            };
            _log.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}
