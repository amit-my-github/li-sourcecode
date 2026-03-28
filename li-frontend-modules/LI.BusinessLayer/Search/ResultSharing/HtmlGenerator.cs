using HtmlTags;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Data.Repository.Dossier;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Html generator class
    /// </summary>
    public class HtmlGenerator : BusinessBase, IHtmlGenerator
    {

        #region Member variables

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The accessible document provider
        /// </summary>
        private readonly IAccessibleDocumentProvider _accessibleDocumentProvider;

        /// <summary>
        /// The font family
        /// </summary>
        private const string FontFamily = "Verdana, Arial, sans-serif";

        /// <summary>
        /// The color code33
        /// </summary>
        private const string ColorCode33 = "#333333";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HtmlGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="accessibleDocumentProvider">The accessible document provider.</param>
        public HtmlGenerator(string subSiteCode, IDossierNoteRepository dossierNoteRepository, IDossierPermalink dossierPermalink, ILogger logger, IAccessibleDocumentProvider accessibleDocumentProvider)
        {
            _dossierNoteRepository = dossierNoteRepository;
            _dossierPermalink = dossierPermalink;
            _logger = logger;
            _accessibleDocumentProvider = accessibleDocumentProvider;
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
            _dossierPermalink.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _accessibleDocumentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierPermalink.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _accessibleDocumentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the specified documents.
        /// </summary>
        /// <param name="shareData">The share data.</param>
        /// <returns>
        /// Returns html string of documents
        /// </returns>
        public string Generate(DocumentShareData shareData)
        {
            var emailHtml = string.Empty;
            if (shareData?.Documents != null && shareData.Documents.Count > 0)
            {
                var html = new StringBuilder();
                var counter = 1;
                if (shareData.Documents.Count == 1)
                {
                    counter = 0;
                }
                var documentIds = shareData.Documents.Select(x => x.Id).ToList();
                ICollection<string> accessibleDocumentIds = null;
                if (shareData.SharedUserId.HasValue && shareData.SharedUserId.Value > 0)
                {
                    accessibleDocumentIds = GetAccessibleDocumentIds(documentIds, shareData.SharedUserId.Value);
                }
                foreach (var document in shareData.Documents)
                {
                    var isAccessibleDocument = accessibleDocumentIds != null && accessibleDocumentIds.Any(x => x.Equals(document.Id));
                    var documentHtml = GetHtml(document, counter, shareData, isAccessibleDocument);
                    html.Append(documentHtml.ToHtmlString() + SpaceRow().ToHtmlString());
                    counter += 1;
                }
                var emailContent = new HtmlTag("table").Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
                emailContent.AppendHtml(html.ToString());
                emailHtml = emailContent.ToString();
            }
            return emailHtml;
        }

        /// <summary>
        /// Gets the link.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="shareData">The share data.</param>
        /// <param name="isAccessibleDocument">True if document is accessible otherwise false.</param>
        /// <returns>
        /// Returns document link
        /// </returns>
        private string GetLink(Model.BusinessModel.SearchV2.Document document, DocumentShareData shareData, bool isAccessibleDocument)
        {
            var link = string.Empty;
            if (!string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.Ordinal))
            {
                link = _dossierPermalink.GetDocumentPermalink(document.Url);
                if (!isAccessibleDocument && string.IsNullOrWhiteSpace(shareData.Uuid))
                {
                    shareData.Uuid = Guid.NewGuid().ToString();
                    Log(shareData.Uuid, shareData.EmailSearchResultRequest.UserId, shareData.Email);
                }
            }
            else
            {
                if (document.DossierSearchInformation?.NoteId != null)
                {
                    var noteUuid = _dossierNoteRepository.GetUuid(document.DossierSearchInformation.NoteId.Value);
                    if (noteUuid != null)
                    {
                        link = _dossierPermalink.GetDossierNotePermalink(noteUuid);
                    }
                }
            }
            return link;
        }

        /// <summary>
        /// Gets the HTML.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="counter">The counter.</param>
        /// <param name="shareData">The share data.</param>
        /// <param name="isAccessibleDocument">True if document is accessible otherwise false.</param>
        /// <returns>
        /// Returns html of documents
        /// </returns>
        private HtmlTag GetHtml(Model.BusinessModel.SearchV2.Document document, int counter, DocumentShareData shareData, bool isAccessibleDocument)
        {
            var brTag = new BrTag();
            var documentTag = new HtmlTag("a").AppendHtml(document.DisplayTitle).Attr("href", GetLink(document, shareData, isAccessibleDocument)).Style("font-size", "13px").Style("color", ColorCode33).Style("line-height", "20px").Style("text-decoration", "none").Style("target", "_blank").Style("font-weight", "bold");
            var mainRow = new HtmlTag("tr");
            if (counter > 0)
            {
                new HtmlTag("td", mainRow).Attr("valign", "top").Style("font-family", FontFamily).Style("font-size", "13px").Style("font-weight", "bold").Style("line-height", "20px").Style("color", ColorCode33).Style("text-align", "left").Style("width", "10px").Style("padding-right", "10px").AppendHtml(counter.ToString(CultureInfo.InvariantCulture) + ".");
            }
            var mainTd = new HtmlTag("td", mainRow).Attr("valign", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("color", ColorCode33).Style("text-align", "left").Append(documentTag).Append(brTag).AppendHtml(document.DisplaySubtitle).Append(brTag);

            if (document.DossierSearchInformation?.AttachedNotes != null && document.DossierSearchInformation.AttachedNotes.Count > 0)
            {
                var attachNoteHtml = new HtmlTag("table", mainTd).Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
                attachNoteHtml.Append(SpaceRow());

                var noteIds = document.DossierSearchInformation.AttachedNotes.Select(a => a.Id).ToList();
                var noteUuids = _dossierNoteRepository.GetUuids(noteIds);
                var noteLink = string.Empty;
                foreach (var attachedNote in document.DossierSearchInformation.AttachedNotes)
                {
                    if (noteUuids != null)
                    {
                        noteLink = _dossierPermalink.GetDossierNotePermalink(noteUuids[attachedNote.Id]);
                    }
                    var attachNoteTag = new HtmlTag("a").AppendHtml(attachedNote.Title).Attr("href", noteLink).Style("font-size", "14px").Style("color", ColorCode33).Style("line-height", "20px").Style("text-decoration", "none").Style("target", "_blank").Style("font-weight", "bold");
                    var attachRow = new HtmlTag("tr");
                    new HtmlTag("td", attachRow).Attr("valign", "top").Attr("width", "5%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("color", ColorCode33).Style("text-align", "left");
                    new HtmlTag("td", attachRow).Attr("valign", "top").Attr("width", "95%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("color", ColorCode33).Style("text-align", "left").Style("padding-bottom", "10px").Append(attachNoteTag).Append(brTag).AppendHtml(attachedNote.Subtitle).Append(brTag);
                    attachNoteHtml.Append(attachRow);
                }
            }
            return mainRow;
        }
        
        /// <summary>
        /// Gets the spacer image.
        /// </summary>
        /// <returns>
        /// Returns spacer image tag
        /// </returns>
        private HtmlTag GetSpacerImage()
        {
            var spacerImage = new HtmlTag("img");
            spacerImage.Attr("src", SpacerImagePath()).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0").Attr("width", "1").Attr("height", "10");
            spacerImage.Style("display", "block");
            return spacerImage;
        }

        /// <summary>
        /// Spacers the image path.
        /// </summary>
        /// <returns>
        /// Returns spacer image path
        /// </returns>
        private string SpacerImagePath()
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/Content/Images/spacer.gif";
        }

        /// <summary>
        /// Spaces the row.
        /// </summary>
        /// <returns>
        /// Returns space row
        /// </returns>
        private HtmlTag SpaceRow()
        {
            var spaceRow = new HtmlTag("tr");
            new HtmlTag("td", spaceRow).Attr("colspan", "2").Attr("valign", "top").Attr("height", "10").Style("height", "10px").Style("font-size", "0").Style("line-height", "0").Append(GetSpacerImage());
            return spaceRow;
        }

        /// <summary>
        /// Logs the specified UUID.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharedUserEmail">The shared user email.</param>
        private void Log(string uuid, int userId, string sharedUserEmail)
        {
            var usageData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                Channel = DocumentShareChannel.EmailSearchResult,
                UserId = userId,
                Remarks = "[SharedUserEmailAddress]:" + sharedUserEmail,
                EventId = EventType.PublicDocumentOpenUrlCreated,
                Token = uuid
            };
            _logger.LogApplicationUsage(usageData);
        }

        /// <summary>
        /// Gets the accessible document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns accessible document ids for specific user
        /// </returns>
        private ICollection<string> GetAccessibleDocumentIds(ICollection<string> documentIds, int userId)
        {
            return _accessibleDocumentProvider.GetDocumentIds(documentIds, userId);
        }

        #endregion
    }
}