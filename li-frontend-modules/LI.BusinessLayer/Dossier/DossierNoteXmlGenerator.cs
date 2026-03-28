using LI.BusinessLayer.AccessCode;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note XML generator class
    /// </summary>
    public class DossierNoteXmlGenerator : BusinessBase, IDossierNoteXmlGenerator
    {
        #region Member variables

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DossierNoteXmlGenerator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        public DossierNoteXmlGenerator(string subSiteCode, IAccessCodeProvider accessCodeProvider, IAppUserRepository appUserRepository, IDossierNoteRepository dossierNoteRepository)
        {
            _accessCodeProvider = accessCodeProvider;
            _appUserRepository = appUserRepository;
            _dossierNoteRepository = dossierNoteRepository;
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
            _accessCodeProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the XML for add dossier note.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        public string GenerateXmlForAddDossierNote(List<DossierNoteDocument> documents)
        {
            return GenerateDossierNoteXml(documents, CrabActionType.Upload);
        }

        /// <summary>
        /// Generates the XML for update dossier note.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        public string GenerateXmlForUpdateDossierNote(List<DossierNoteDocument> documents)
        {
            return GenerateDossierNoteXml(documents, CrabActionType.Update);
        }

        /// <summary>
        /// Generates the XML for delete dossier note.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        public string GenerateXmlForDeleteDossierNote(List<string> documentIds)
        {
            var postData = new StringBuilder();
            if (documentIds != null && documentIds.HasItem())
            {
                foreach (var item in documentIds)
                {
                    if (postData.Length > 0)
                    {
                        postData.Append("&");
                    }
                    postData.Append(string.Format(CultureInfo.InvariantCulture, "documentId={0}", item));
                }
            }
            return postData.ToString();
        }

        /// <summary>
        /// Generates the dossier note XML.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="action">The action.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private string GenerateDossierNoteXml(List<DossierNoteDocument> documents, string action)
        {
            if (documents.HasItem())
            {
                var dossierNoteBatch = GenerateDossierNoteBatch(documents, action);
                return ConvertToXml(dossierNoteBatch);
            }
            return null;
        }

        /// <summary>
        /// Generates the dossier note batch.
        /// </summary>
        /// <param name="dossierNoteDocuments">The dossier note documents.</param>
        /// <param name="action">The action.</param>
        /// <returns>
        /// Returns xml element
        /// </returns>
        private XElement GenerateDossierNoteBatch(List<DossierNoteDocument> dossierNoteDocuments, string action)
        {
            var userIds = dossierNoteDocuments.Select(document => document.UserId).ToList();
            var userData = _appUserRepository.GetUserDataForDossierNoteIndexing(userIds);

            var dossierNoteIds = dossierNoteDocuments.Where(document => document.NoteId.HasValue).Select(document => document.NoteId.Value).ToList();
            var dossierNoteData = _dossierNoteRepository.GetDossierNoteDataForIndexing(dossierNoteIds);

            var recordsNode = new XElement("Records");
            foreach (var item in dossierNoteDocuments)
            {
                var userDetail = userData.Where(user => user.UserID == item.UserId).Select(user => user).FirstOrDefault();
                var dossierNoteDetail = dossierNoteData.Where(document => item.NoteId.HasValue && document.ID == item.NoteId.Value).Select(document => document).FirstOrDefault();

                if (string.Equals(action, CrabActionType.Upload, StringComparison.OrdinalIgnoreCase))
                {
                    recordsNode.Add(GetXmlElementForAddOrUpdate(item, userDetail, dossierNoteDetail, true));
                }
                else if (string.Equals(action, CrabActionType.Update, StringComparison.OrdinalIgnoreCase))
                {
                    recordsNode.Add(GetXmlElementForAddOrUpdate(item, userDetail, dossierNoteDetail, false));
                }
            }
            var batchNode = new XElement("Batch");
            batchNode.Add(recordsNode);
            return batchNode;
        }

        /// <summary>
        /// Gets the XML element for add or update.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="userDetail">The user detail.</param>
        /// <param name="dossierNoteDetail">The dossier note detail.</param>
        /// <param name="isAdd">if set to <c>true</c> is add.</param>
        /// <returns>
        /// Returns x element
        /// </returns>
        private XElement GetXmlElementForAddOrUpdate(DossierNoteDocument document, AppUserDTO userDetail, DossierNoteDTO dossierNoteDetail, bool isAdd)
        {
            var recordNode = new XElement(DossierNoteField.Record);
            recordNode.Add(new XElement(DossierNoteField.Action, isAdd ? CrabActionType.Upload : CrabActionType.Update));
            recordNode.Add(new XElement(DossierNoteField.UserId, document.UserId));
            recordNode.Add(new XElement(DossierNoteField.DossierId, document.DossierId));
            recordNode.Add(new XElement(DossierNoteField.SpecialDocumentType, ResultDocumentType.DossierNote));
            recordNode.Add(new XElement(DossierNoteField.AccessCode, document.IsPublic ? _accessCodeProvider.GetDossierNotePublicAccessCode(document.DossierId) : _accessCodeProvider.GetDossierNotePrivateAccessCode(document.DossierId, document.UserId)));
            recordNode.Add(new XElement(DossierNoteField.Title, new XCData(document.Title)));
            if (!string.IsNullOrWhiteSpace(document.Text))
            {
                recordNode.Add(new XElement(DossierNoteField.Text, new XCData(document.Text)));
            }
            if (!string.IsNullOrWhiteSpace(document.Link))
            {
                recordNode.Add(new XElement(DossierNoteField.Url2, new XCData(document.Link)));
            }
            if (document.PublicationDate.HasValue)
            {
                var publicationDate = document.PublicationDate.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                recordNode.Add(new XElement(DossierNoteField.PublicationDate, publicationDate));
            }
            if (!string.IsNullOrWhiteSpace(document.Author))
            {
                recordNode.Add(new XElement(DossierNoteField.Author, new XCData(document.Author)));
            }
            if (userDetail != null)
            {
                recordNode.Add(new XElement(DossierNoteField.CompanyId, userDetail.CompID));
                recordNode.Add(new XElement(DossierNoteField.CompanyName, new XCData(userDetail.CompanyName)));
                recordNode.Add(new XElement(DossierNoteField.UserEmail, new XCData(userDetail.Email)));
            }
            var uuid = string.Empty;
            if (dossierNoteDetail != null)
            {
                if (!isAdd && !string.IsNullOrWhiteSpace(dossierNoteDetail.DocumentID))
                {
                    recordNode.Add(new XElement(DossierNoteField.DocumentId, new XCData(dossierNoteDetail.DocumentID)));
                }
                uuid = dossierNoteDetail.Uuid;
            }
            if (!string.IsNullOrWhiteSpace(uuid))
            {
                recordNode.Add(new XElement(DossierNoteField.Url, new XCData(Document.DocumentUtility.GetDossierNoteUrl(uuid, SubSiteCode))));
            }
            return recordNode;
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
