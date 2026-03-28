using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Solr.Data;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Annotation XML generator class
    /// </summary>
    public class AnnotationXmlGenerator : BusinessBase, IAnnotationXmlGenerator
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The annotation provider
        /// </summary>
        private readonly IAnnotationProvider _annotationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AnnotationXmlGenerator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="annotationProvider">The annotation repository.</param>
        public AnnotationXmlGenerator(string subSiteCode, IAppUserRepository appUserRepository, IAnnotationProvider annotationProvider)
        {
            _appUserRepository = appUserRepository;
            _annotationProvider = annotationProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _annotationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _annotationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the XML for add annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        public string GenerateAddAnnotationXml(SaveAnnotationRequest request)
        {
            return GenerateAnnotationXml(request, CrabActionType.Upload);
        }

        /// <summary>
        /// Generates the XML for update annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        public UpdateXmlResponse GenerateUpdateAnnotationXml(SaveAnnotationRequest request)
        {
            var xmlString = GenerateAnnotationXml(request, CrabActionType.Update);
            return !string.IsNullOrWhiteSpace(xmlString) ? new UpdateXmlResponse { UpdateXml = xmlString, Status = ResponseStatus.Success } : new UpdateXmlResponse { Status = ResponseStatus.NoAccess };

        }

        /// <summary>
        /// Generates the delete request query string.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns delete request query string
        /// </returns>
        public DeleteResponse GenerateDeleteRequestQueryString(DeleteAnnotationRequest request)
        {
            if (request == null)
            {
                return new DeleteResponse { Status = ResponseStatus.NoAccess };
            }
            var annotationRequest = Mapper.Map<DeleteAnnotationRequest, AnnotationRequest>(request);
            return !request.IsAuthenticationRequired || (request.IsAuthenticationRequired && _annotationProvider.IsRequestAuthorized(annotationRequest)) ? new DeleteResponse { QueryString = "documentId=" + request.DocumentId, Status = ResponseStatus.Success } : new DeleteResponse { Status = ResponseStatus.NoAccess };
        }

        /// <summary>
        /// Generates the annotation XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="action">The action.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private string GenerateAnnotationXml(SaveAnnotationRequest request, string action)
        {
            var xmlString = string.Empty;
            if (request != null)
            {
                var annotationBatch = GenerateAnnotationBatch(request, action);
                if (annotationBatch != null)
                {
                    xmlString = ConvertToXml(annotationBatch);
                }
            }
            return xmlString;
        }

        /// <summary>
        /// Generates the annotation batch.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="action">The action.</param>
        /// <returns>
        /// Returns xml element
        /// </returns>
        private XElement GenerateAnnotationBatch(SaveAnnotationRequest request, string action)
        {
            var userData = _appUserRepository.GetUserDataForDossierNoteIndexing(new List<int> { request.UserId });
            var recordsNode = new XElement(AnnotationField.Records);
            var batchNode = new XElement(AnnotationField.Batch);
            var userDetail = userData.Where(user => user.UserID == request.UserId).Select(user => user).FirstOrDefault();
            if (string.Equals(action, CrabActionType.Upload, StringComparison.OrdinalIgnoreCase))
            {
                recordsNode.Add(GetXmlElementForAdd(request, userDetail));
                batchNode.Add(recordsNode);
            }
            else if (string.Equals(action, CrabActionType.Update, StringComparison.OrdinalIgnoreCase))
            {
                var documentId = request.DocumentId;
                var annotationResponse = _annotationProvider.GetAnnotationRecord(new AnnotationRequest { DocumentId = documentId, CompanyId = request.CompanyId, UserId = request.UserId, IsAuthenticationRequired = request.IsAuthenticationRequired });
                if (annotationResponse != null && annotationResponse.Status == ResponseStatus.Success)
                {
                    recordsNode.Add(GetXmlElementForUpdate(request, userDetail, annotationResponse.Record));
                    batchNode.Add(recordsNode);
                }
                else
                {
                    batchNode = null;
                }
            }
            return batchNode;
        }

        /// <summary>
        /// Gets the XML element for add.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="userDetail">The user detail.</param>
        /// <returns>
        /// Returns xml element
        /// </returns>
        private XElement GetXmlElementForAdd(SaveAnnotationRequest request, AppUserDTO userDetail)
        {
            var recordNode = new XElement(AnnotationField.Record);
            recordNode.Add(new XElement(AnnotationField.Action, CrabActionType.Upload));
            recordNode.Add(new XElement(AnnotationField.UserId, request.UserId));
            if (userDetail != null)
            {
                recordNode.Add(new XElement(AnnotationField.CompanyId, userDetail.CompID));
                recordNode.Add(new XElement(AnnotationField.CompanyName, new XCData(userDetail.CompanyName)));
                recordNode.Add(new XElement(AnnotationField.UserEmail, new XCData(userDetail.Email)));
            }
            recordNode.Add(new XElement(AnnotationField.SpecialDocumentType, DocumentVisibility.Annotation));
            recordNode.Add(new XElement(AnnotationField.AccessCode, AnnotationAccessCodeProvider.GetAccessCode(request.CompanyId, request.UserId, SubSiteCode)));
            recordNode.Add(new XElement(AnnotationField.Title, new XCData(request.Text)));
            if (!string.IsNullOrWhiteSpace(request.Quote))
            {
                recordNode.Add(new XElement(AnnotationField.Text, new XCData(request.Quote)));
            }
            recordNode.Add(new XElement(AnnotationField.StartPath, new XCData(request.Range.Start)));
            recordNode.Add(new XElement(AnnotationField.EndPath, new XCData(request.Range.End)));
            recordNode.Add(new XElement(AnnotationField.StartOffset, request.Range.StartOffset));
            recordNode.Add(new XElement(AnnotationField.EndOffset, request.Range.EndOffset));
            recordNode.Add(new XElement(AnnotationField.ForDocumentId, new XCData(request.ForDocumentId)));
            if (!string.IsNullOrWhiteSpace(request.Source))
            {
                recordNode.Add(new XElement(AnnotationField.Source, new XCData(request.Source)));
            }
            recordNode.Add(new XElement(AnnotationField.Url, new XCData(GetAnnotationUrl(request.Uuid))));
            if (request.DateCreated.HasValue)
            {
                var date = request.DateCreated.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                recordNode.Add(new XElement(AnnotationField.DateCreated, date));
            }
            return recordNode;
        }

        /// <summary>
        /// Gets the XML element for update.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="userDetail">The user detail.</param>
        /// <param name="annotation">The annotation.</param>
        /// <returns>
        /// Returns xml element
        /// </returns>
        private XElement GetXmlElementForUpdate(SaveAnnotationRequest request, AppUserDTO userDetail, Record annotation)
        {
            var recordNode = new XElement(AnnotationField.Record);
            recordNode.Add(new XElement(AnnotationField.Action, CrabActionType.Update));
            recordNode.Add(new XElement(AnnotationField.UserId, request.UserId));
            if (userDetail != null)
            {
                recordNode.Add(new XElement(AnnotationField.CompanyId, userDetail.CompID));
                recordNode.Add(new XElement(AnnotationField.CompanyName, new XCData(userDetail.CompanyName)));
                recordNode.Add(new XElement(AnnotationField.UserEmail, new XCData(userDetail.Email)));
            }
            recordNode.Add(new XElement(AnnotationField.SpecialDocumentType, DocumentVisibility.Annotation));
            recordNode.Add(new XElement(AnnotationField.AccessCode, AnnotationAccessCodeProvider.GetAccessCode(request.CompanyId, request.UserId, SubSiteCode)));
            recordNode.Add(new XElement(AnnotationField.Title, new XCData(annotation.Title)));
            if (!string.IsNullOrWhiteSpace(request.Quote))
            {
                recordNode.Add(new XElement(AnnotationField.Text, new XCData(request.Quote)));
            }
            recordNode.Add(new XElement(AnnotationField.StartPath, new XCData(annotation.StartPath)));
            recordNode.Add(new XElement(AnnotationField.EndPath, new XCData(annotation.EndPath)));
            recordNode.Add(new XElement(AnnotationField.StartOffset, annotation.StartOffset));
            recordNode.Add(new XElement(AnnotationField.EndOffset, annotation.EndOffset));
            recordNode.Add(new XElement(AnnotationField.ForDocumentId, new XCData(annotation.ForDocumentId)));
            if (!string.IsNullOrWhiteSpace(annotation.Source))
            {
                recordNode.Add(new XElement(AnnotationField.Source, new XCData(annotation.Source)));
            }
            recordNode.Add(new XElement(AnnotationField.Url, new XCData(annotation.Url)));
            recordNode.Add(new XElement(AnnotationField.DateCreated, annotation.DateCreated));
            if (request.DateModified.HasValue)
            {
                var date = request.DateModified.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                recordNode.Add(new XElement(AnnotationField.DateModified, date));
            }
            recordNode.Add(new XElement(AnnotationField.DocumentId, new XCData(request.DocumentId)));
            return recordNode;
        }

        /// <summary>
        /// Gets the annotation url.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <returns>
        /// Returns annotation url
        /// </returns>
        private string GetAnnotationUrl(string uuid)
        {
            var url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).TrimEnd('/') + ConfigurationParameter.AnnotationUrlFormat;
            return string.Format(CultureInfo.InvariantCulture, url, uuid);
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        #endregion

    }
}
