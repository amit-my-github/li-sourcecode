using HtmlTags;
using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Security;
using LI.Model.BusinessModel.Awareness;
using LI.Resources.Localization;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Placeholder = LI.Core.Common.Constants.Placeholder;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Email constructor class
    /// </summary>
    public class CombinedEmailGenerator : ICombinedEmailGenerator
    {
        #region Member variables

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _sub site information
        /// </summary>
        private ISubSiteInformation _subSiteInformation;
        
        /// <summary>
        /// The _non combined view identifier storage
        /// </summary>
        private INonCombinedViewIdentifierStorage _nonCombinedViewIdentifierStorage;

        /// <summary>
        /// The _awareness box cleanup
        /// </summary>
        private IAwarenessBoxCleanup _awarenessBoxCleanup;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The _spacer image path
        /// </summary>
        private string _spacerImagePath = string.Empty;

        /// <summary>
        /// The font family
        /// </summary>
        private const string FontFamily = "Arial, Helvetica, sans-serif";

        /// <summary>
        /// The color code33
        /// </summary>
        private const string ColorCode33 = "#333333";

        /// <summary>
        /// The color code66
        /// </summary>
        private const string ColorCode66 = "#666666";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ISubSiteInformation SubSiteInformation
        {
            get { return _subSiteInformation ?? (_subSiteInformation = ObjectFactory.GetInstance<SubSiteInformation>()); }
            set { _subSiteInformation = value; }
        }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the non combined view identifier storage.
        /// </summary>
        /// <value>
        /// The non combined view identifier storage.
        /// </value>
        public INonCombinedViewIdentifierStorage NonCombinedViewIdentifierStorage
        {
            get { return _nonCombinedViewIdentifierStorage ?? (_nonCombinedViewIdentifierStorage = ObjectFactory.GetInstance<INonCombinedViewIdentifierStorage>()); }
            set { _nonCombinedViewIdentifierStorage = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box cleanup.
        /// </summary>
        /// <value>
        /// The awareness box cleanup.
        /// </value>
        public IAwarenessBoxCleanup AwarenessBoxCleanup
        {
            get { return _awarenessBoxCleanup ?? (_awarenessBoxCleanup = ObjectFactory.GetInstance<IAwarenessBoxCleanup>()); }
            set { _awarenessBoxCleanup = value; }
        }

        /// <summary>
        /// Gets or sets the awareness sent provider.
        /// </summary>
        /// <value>
        /// The awareness sent provider.
        /// </value>
        public IAwarenessSentProvider AwarenessSentProvider
        {
            get { return _awarenessSentProvider ?? (_awarenessSentProvider = ObjectFactory.GetInstance<IAwarenessSentProvider>()); }
            set { _awarenessSentProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Constructs the combined mail.
        /// </summary>
        /// <param name="combinedAlerts">The combined alerts.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns consolidate html for combined user preferences
        /// </returns>
        public Dictionary<string, string> ConstructCombinedEmail(CombinedAlertsDetails combinedAlerts, string uiCultureCode)
        {
            var alertSiteCode = combinedAlerts.CombineAlertItems[0].SubSiteCode;
            _spacerImagePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, alertSiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.BasicImagePath + "/spacer.gif";
            var repeatContents = new StringBuilder();
            var distAlerts = combinedAlerts.CombineAlertItems.Select(x => x.AlertId).Distinct();
            var extraLogInfo = new StringBuilder();
            foreach (var alertId in distAlerts)
            {
                int loopSafeAlertId = alertId;
                var selectedAlerts = combinedAlerts.CombineAlertItems.Where(x => x.AlertId == loopSafeAlertId).Select(x => x).ToList();
                var isSeparateCc = selectedAlerts[0].IsSeparateCc;
                var htmlBuilder = new StringBuilder();
                foreach (var alertItem in selectedAlerts)
                {
                    var viewId = GetViewId(alertItem);
                    if (!string.IsNullOrWhiteSpace(viewId))
                    {
                        viewId = GetStoredViewId(alertItem, viewId);
                        if (alertItem.NumberOfResults > 0)
                        {
                            switch (alertItem.SearchType.Trim())
                            {
                                case SearchType.DocumentBrowserWithBron:
                                case SearchType.CurrentContent:
                                    {
                                        if (isSeparateCc)
                                        {
                                            repeatContents.Append(ConstructHtmlForCurrentContentOrPerBronSearch(alertItem, viewId, alertSiteCode, htmlBuilder, uiCultureCode));
                                            htmlBuilder = new StringBuilder();
                                        }
                                        else
                                        {
                                            repeatContents.Append(ConstructHtmlForOtherSearch(alertItem, viewId, alertSiteCode, uiCultureCode));
                                        }
                                        combinedAlerts.AwarenessIdsToUpdate.Add(AddSourceDetails(alertItem, viewId));
                                        break;
                                    }
                                default:
                                    {
                                        repeatContents.Append(ConstructHtmlForOtherSearch(alertItem, viewId, alertSiteCode, uiCultureCode));
                                        combinedAlerts.AwarenessIdsToUpdate.Add(new SourceInfo { AlertId = alertItem.AlertId, ViewId = viewId, SubSiteCode = alertItem.SubSiteCode, SubSiteId = alertItem.SubSiteId, Source = alertItem.Source });
                                        break;
                                    }
                            }
                            combinedAlerts.IncludedAlertIds.Add(alertItem.AlertId);
                            Logger.Info(new LogData { OtherDetails = @" Alert included in combine mail. ", AlertId = alertItem.AlertId, AlertName = alertItem.AlertName, UserId = combinedAlerts.UserId, UserEmailAddress = combinedAlerts.CombineAlertItems[0].EmailAddress, SearchType = alertItem.SearchType, Source = alertItem.Source });
                            if (extraLogInfo.Length == 0)
                            {
                                extraLogInfo.Append(" Combined email, [ALERT IDS]: ");
                            }
                            extraLogInfo.Append(alertItem.AlertId.ToString(CultureInfo.InvariantCulture) + "(" + Convert.ToString(viewId, CultureInfo.InvariantCulture) + ") ");
                        }
                        else
                        {
                            CheckStatus(combinedAlerts, alertItem);
                        }
                    }
                }
            }
            var contents = GetEmailTemplate(combinedAlerts.CombineAlertItems[0].UserName, combinedAlerts.CombineAlertItems[0].EmailAddress, repeatContents.ToString());
            combinedAlerts.ExtraLogInfo = extraLogInfo.Length > 0 ? extraLogInfo.ToString() : string.Empty;
            return contents;
        }

        /// <summary>
        /// Gets the stored view identifier.
        /// </summary>
        /// <param name="alertItem">The alert item.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns stored view id
        /// </returns>
        private string GetStoredViewId(CombinedAlertInfo alertItem, string viewId)
        {
            if (alertItem.IsOwner)
            {
                var viewIdKey = alertItem.AlertId.ToString(CultureInfo.InvariantCulture) + "#" + alertItem.UserId.ToString(CultureInfo.InvariantCulture);
                if (!string.IsNullOrWhiteSpace(alertItem.Source))
                {
                    viewIdKey = viewIdKey + "#" + alertItem.Source;
                }

                var storedViewId = NonCombinedViewIdentifierStorage.GetViewId(viewIdKey);
                if (!string.IsNullOrWhiteSpace(storedViewId))
                {
                    viewId = storedViewId;
                }
            }

            return viewId;
        }

        /// <summary>
        /// Checks the status.
        /// </summary>
        /// <param name="combinedAlerts">The combined alerts.</param>
        /// <param name="alertItem">The alert item.</param>
        private void CheckStatus(CombinedAlertsDetails combinedAlerts, CombinedAlertInfo alertItem)
        {
            var status = AwarenessBoxCleanup.RemoveByAlertId(alertItem.AlertId, combinedAlerts.UserId, alertItem.Source);
            if (status == HttpStatusCode.OK)
            {
                Logger.Info(new LogData { OtherDetails = @" Document not found for alert - Cleanup operation has been performed from combine mail for alert. ", AlertId = alertItem.AlertId, AlertName = alertItem.AlertName, UserId = combinedAlerts.UserId, UserEmailAddress = combinedAlerts.CombineAlertItems[0].EmailAddress, SearchType = alertItem.SearchType, Source = alertItem.Source });
            }
        }

        /// <summary>
        /// Gets the view identifier.
        /// </summary>
        /// <param name="alertItem">The alert item.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetViewId(CombinedAlertInfo alertItem)
        {
            AwarenessSentProvider.SubSiteCode = alertItem.SubSiteCode;
            return AwarenessSentProvider.GetUnsentViewIdOfAlert(new AwarenessSentRequest { AlertId = alertItem.AlertId, UserId = alertItem.UserId, Source = !string.IsNullOrWhiteSpace(alertItem.Source) && alertItem.IsSeparateCc ? alertItem.Source : null });
        }

        /// <summary>
        /// Gets the replay alert URL.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="siteCode">The site code.</param>
        /// <returns>
        /// Returns replay alert url 
        /// </returns>
        private string GetReplayAlertUrl(string viewId, string siteCode)
        {
            var replayAlert = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, siteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.ReplayAlertUrl;
            string urlCode = SubSiteInformation.IsDefaultSite(siteCode) ? string.Empty : $"{siteCode}/";
            var queryStrings = new Dictionary<string, string> { { "viewId", viewId } };
            return string.Format(CultureInfo.InvariantCulture, replayAlert, urlCode, "/" + viewId + "?" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(queryStrings).ToUrlEncode());
        }

        /// <summary>
        /// Gets the HTML encoded value.
        /// </summary>
        /// <param name="objValue">The object value.</param>
        /// <returns>
        /// Returns html encode value
        /// </returns>
        private static string GetHtmlEncodedValue(object objValue)
        {
            return objValue != null && objValue != DBNull.Value ? System.Web.HttpUtility.HtmlEncode(objValue) : string.Empty;
        }

        /// <summary>
        /// Gets the type of the alert.
        /// </summary>
        /// <param name="frequency">The frequency.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Return alert type
        /// </returns>
        private static string GetAlertType(string frequency, string uiCultureCode)
        {
            var returnVal = string.Empty;
            switch (frequency)
            {
                case AlertFrequency.Intraday:
                    {
                        returnVal = TextResourceManager.GetResource(TextResourceKeys.AlertSenderIntraday, uiCultureCode);
                        break;
                    }
                case AlertFrequency.Weekly:
                    {
                        returnVal = TextResourceManager.GetResource(TextResourceKeys.AlertSenderWeekly, uiCultureCode);
                        break;
                    }
                case AlertFrequency.Daily:
                    {
                        returnVal = TextResourceManager.GetResource(TextResourceKeys.AlertSenderDaily, uiCultureCode);
                        break;
                    }
            }
            return returnVal;
        }
       
        /// <summary>
        /// Adds the source details.
        /// </summary>
        /// <param name="cmdAlertInfo">The command alert information.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Source information
        /// </returns>
        private static SourceInfo AddSourceDetails(CombinedAlertInfo cmdAlertInfo, string viewId)
        {
            return new SourceInfo { AlertId = cmdAlertInfo.AlertId, Source = cmdAlertInfo.Source, IssueNumber = cmdAlertInfo.IssueNumber, ViewId = viewId, SubSiteId = cmdAlertInfo.SubSiteId, SubSiteCode = cmdAlertInfo.SubSiteCode };
        }

        /// <summary>
        /// Gets the final content.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="email">The email.</param>
        /// <param name="htmlContent">Content of the HTML.</param>
        /// <returns>
        /// Returns final html content 
        /// </returns>
        private static Dictionary<string, string> GetEmailTemplate(string userName, string email, string htmlContent)
        {
            return new Dictionary<string, string>{
                {Placeholder.UserName, GetHtmlEncodedValue(userName)},
                {Placeholder.EmailAddress,email},
                {Placeholder.EmailInfo, htmlContent}
            };
        }

        /// <summary>
        /// Gets the non source part.
        /// </summary>
        /// <param name="alertItem">The alert item.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="alertSiteCode">The alert site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns html for BS,NS,CS, SS(When SeparateCC -> OFF) related search
        /// </returns>
        private HtmlTag ConstructHtmlForOtherSearch(CombinedAlertInfo alertItem, string viewId, string alertSiteCode, string uiCultureCode)
        {
            var emailContentTable = new TableTag();
            var spacerImage = GetSpacerImage();
            var strongTag = new HtmlTag("strong");
            strongTag.Text(alertItem.AlertName);
            var info = string.Format(CultureInfo.InvariantCulture, "{0} ({1}, {2}) - {3} ", strongTag, GetAlertType(alertItem.AlertType, uiCultureCode), SearchTypeHelper.GetSearchType(alertItem.SearchType, uiCultureCode).ToLower(CultureInfo.CurrentCulture), CultureHelper.FormatNumber(uiCultureCode, alertItem.NumberOfResults) + (alertItem.NumberOfResults > 1 ? " " + TextResourceManager.GetResource(TextResourceKeys.AlertSenderResults, uiCultureCode) : " " + TextResourceManager.GetResource(TextResourceKeys.AlertSenderResult, uiCultureCode)));
            if (!string.IsNullOrWhiteSpace(alertItem.Remarks))
            {
                var spanTag = new HtmlTag("span").Style("color", ColorCode66).Text(alertItem.Remarks);
                info = info + string.Format(CultureInfo.InvariantCulture, "{0}{1}", "<br>", spanTag);
            }
            var replayAlertLink = new HtmlTag("a").AppendHtml(info).Attr("href", !(string.Equals(alertItem.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase) && !alertItem.IsOwner) ? GetReplayAlertUrl(viewId, alertSiteCode) : "#").Style("font-size", "12px").Style("color", ColorCode33).Style("text-decoration", "none").Style("target", "_blank");
            emailContentTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            emailContentTable.AddBodyRow(c => c.Cell().Attr("valign", "top").Attr("colspan", "2").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Append(replayAlertLink));
            emailContentTable.AddBodyRow(c => c.Cell().Attr("valign", "top").Attr("colspan", "2").Attr("height", "10").Style("height", "10px").Style("font-size", "0").Style("line-height", "0").Append(spacerImage.Attr("width", "1").Attr("height", "10")));
            return emailContentTable;
        }

        /// <summary>
        /// Constructs the current content information.
        /// </summary>
        /// <param name="alertItem">The alert item.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="alertSiteCode">The alert site code.</param>
        /// <param name="htmlBuilder">The cc not separate details.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns HTML for currentContent and PB Info
        /// </returns>
        private HtmlTag ConstructHtmlForCurrentContentOrPerBronSearch(CombinedAlertInfo alertItem, string viewId, string alertSiteCode, StringBuilder htmlBuilder, string uiCultureCode)
        {
            var resultText = alertItem.NumberOfResults > 1 ? " " + TextResourceManager.GetResource(TextResourceKeys.AlertSenderResults, uiCultureCode) : " " + TextResourceManager.GetResource(TextResourceKeys.AlertSenderResult, uiCultureCode);
            var spacerImage = GetSpacerImage();
            var replayAlertLink = new HtmlTag("a").AppendHtml(GetHtmlEncodedValue(alertItem.Source) + " - " + CultureHelper.FormatNumber(uiCultureCode, alertItem.NumberOfResults) + " " + resultText).Attr("href", GetReplayAlertUrl(viewId, alertSiteCode)).Style("font-size", "12px").Style("color", ColorCode33).Style("text-decoration", "none").Style("font-weight", "bold").Style("target", "_blank");
            htmlBuilder.Append(replayAlertLink + "<br>");
            var strongTag = new HtmlTag("strong");
            strongTag.Text(alertItem.AlertName);
            var temp = new StringBuilder();
            temp.Append(string.Format(CultureInfo.InvariantCulture, "{0}({1}, {2})", strongTag, GetAlertType(alertItem.AlertType, uiCultureCode), SearchTypeHelper.GetSearchType(alertItem.SearchType, uiCultureCode)));
            if (!string.IsNullOrWhiteSpace(alertItem.Remarks))
            {
                var spanTag = new HtmlTag("span").Style("color", ColorCode66).AppendHtml(GetHtmlEncodedValue(alertItem.Remarks));
                temp.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", "<br>", spanTag));
            }
            var emailContentTable = new HtmlTag("table");
            emailContentTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tableRow1 = new HtmlTag("tr");
            new HtmlTag("td", tableRow1).Attr("valign", "top").Attr("colspan", "2").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").AppendHtml(temp.ToString());
            emailContentTable.Append(tableRow1);

            var tableRow2 = new HtmlTag("tr");
            new HtmlTag("td", tableRow2).Attr("valign", "top").Attr("colspan", "2").Attr("height", "10").Style("height", "10px").Style("font-size", "0").Style("line-height", "0").Append(spacerImage.Attr("width", "1").Attr("height", "10"));
            emailContentTable.Append(tableRow2);

            var tableRow3 = new HtmlTag("tr");
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "20").Append(spacerImage.Attr("width", "20").Attr("height", "1"));
            new HtmlTag("td", tableRow3).Attr("valign", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").AppendHtml(htmlBuilder.ToString());
            emailContentTable.Append(tableRow3);

            var tableRow4 = new HtmlTag("tr");
            new HtmlTag("td", tableRow4).Attr("valign", "top").Attr("colspan", "2").Attr("height", "10").Style("height", "10px").Style("font-size", "0").Style("line-height", "0").Append(spacerImage.Attr("width", "1").Attr("height", "10"));
            emailContentTable.Append(tableRow4);

            return emailContentTable;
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
            spacerImage.Attr("src", _spacerImagePath).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0");
            spacerImage.Style("display", "block");
            return spacerImage;
        }

        #endregion
    }
}