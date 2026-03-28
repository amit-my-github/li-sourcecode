using HtmlTags;
using LI.AlertsSender.Common;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Resources.Localization;
using System;
using System.Globalization;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Email header class
    /// </summary>
    public class EmailHeader : IEmailHeader
    {
        #region Member variables

        /// <summary>
        /// The _alert information
        /// </summary>
        private Alert _alertInfo;

        /// <summary>
        /// The _spacer image path
        /// </summary>
        private string _spacerImagePath = string.Empty;

        #endregion

        #region Methods

        /// <summary>
        /// Constructs the email header.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="lastAlertCheckDate">The last alert check date.</param>
        /// <param name="headerCriteria">The header criteria.</param>
        /// <param name="isCollection">if set to true it is collection otherwise not.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns header content
        /// </returns>
        public string ConstructHeader(Alert alertInfo, DateTime? lastAlertCheckDate, string headerCriteria, bool isCollection, string uiCultureCode)
        {
            _alertInfo = alertInfo;
            var criteria = new System.Text.StringBuilder();
            var gezochtOp = string.Empty;
            var isShowAdvMsg = false;
            var zoekCriteriaCaption = string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderSearchCriteria, uiCultureCode));
            if (string.Equals(_alertInfo.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
            {
                isShowAdvMsg = IsShownAdvanceMessage(_alertInfo);
                gezochtOp = !string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.SearchText) ? _alertInfo.SearchInfo.SearchText : string.Format(CultureInfo.InvariantCulture, "[{0}]", TextResourceManager.GetResource(TextResourceKeys.AlertSenderNoSearchText, uiCultureCode));

            }
            else if (string.Equals(_alertInfo.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase))
            {
                criteria = new System.Text.StringBuilder();
                if (!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.SearchText))
                {
                    gezochtOp = _alertInfo.SearchInfo.SearchText;
                }
            }
            else if (string.Equals(_alertInfo.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(headerCriteria))
                {
                    criteria.Append(headerCriteria);
                }
            }
            else if (string.Equals(_alertInfo.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && isCollection && !string.IsNullOrWhiteSpace(headerCriteria))
            {
                criteria.Append(headerCriteria);
            }

            if (string.Equals(_alertInfo.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                zoekCriteriaCaption = string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderSourceCriteria, uiCultureCode));
                if (!string.IsNullOrWhiteSpace(headerCriteria))
                {
                    criteria.Append(headerCriteria);
                }
            }
            if (isShowAdvMsg)
            {
                zoekCriteriaCaption = string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderCriteria, uiCultureCode));
                criteria.Append(TextResourceManager.GetResource(TextResourceKeys.AdvanceSearchCriteriaMessage, uiCultureCode));
            }
            var headerContnet = GetAlertEmailHeader(lastAlertCheckDate, gezochtOp, criteria, zoekCriteriaCaption, uiCultureCode);
            return headerContnet;
        }

        /// <summary>
        /// Gets the alert email header.
        /// </summary>
        /// <param name="lastAlertCheckDate">The last alert check date.</param>
        /// <param name="gezochtOp">The gezocht op.</param>
        /// <param name="criteria">The criteria.</param>
        /// <param name="zoekCriteriaCaption">The zoek criteria caption.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns header content
        /// </returns>
        private string GetAlertEmailHeader(DateTime? lastAlertCheckDate, string gezochtOp, System.Text.StringBuilder criteria, string zoekCriteriaCaption, string uiCultureCode)
        {

            _spacerImagePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.BasicImagePath + "/spacer.gif";
            var spacerImage = new HtmlTag("img");
            spacerImage.Attr("src", _spacerImagePath).Attr("align", "top").Attr("width", "1").Attr("height", "20").Attr("alt", string.Empty).Attr("border", "0");
            spacerImage.Style("display", "block");
            var emailHeaderTable = new HtmlTag("table");
            emailHeaderTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tableRow1 = new HtmlTag("tr");
            new HtmlTag("td", tableRow1).Attr("valign", "top").Attr("height", "20").Style("height", "20px").Style("font-size", "0").Style("line-height", "0").Append(spacerImage);
            emailHeaderTable.Append(tableRow1);
            if (_alertInfo.Frequency != AlertFrequency.Intraday && lastAlertCheckDate.HasValue)
            {
                GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderAlertName, uiCultureCode)), GetHtmlEncodedValue(_alertInfo.Name) + string.Format(CultureInfo.InvariantCulture, "<br>{0} ", TextResourceManager.GetResource(TextResourceKeys.AlertSenderDocumentAddedTo, uiCultureCode)) + Convert.ToString(lastAlertCheckDate.Value.Date.Day, CultureInfo.InvariantCulture).PadLeft(2, '0') + "." + Convert.ToString(lastAlertCheckDate.Value.Date.Month, CultureInfo.InvariantCulture).PadLeft(2, '0') + "." + lastAlertCheckDate.Value.Date.Year.ToString(CultureInfo.InvariantCulture), emailHeaderTable);
            }
            else
            {
                GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderAlertName, uiCultureCode)), GetHtmlEncodedValue(_alertInfo.Name), emailHeaderTable);
            }
            if (!string.IsNullOrWhiteSpace(_alertInfo.Remarks))
            {
                GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderAlertRemarks, uiCultureCode)), GetHtmlEncodedValue(_alertInfo.Remarks), emailHeaderTable);
            }
            if (criteria.Length > 0)
            {
                GetAlertEmailHeaderRow(zoekCriteriaCaption, criteria.ToString(), emailHeaderTable);
            }
            if (_alertInfo.SearchInfo != null)
            {
                if (!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.TitleText))
                {
                    GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderSearchInTitle, uiCultureCode)), _alertInfo.SearchInfo.TitleText, emailHeaderTable);
                }
                if (!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.NotText))
                {
                    GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderWithoutTheWords, uiCultureCode)), _alertInfo.SearchInfo.NotText, emailHeaderTable);
                }
                if (!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.AuthorText))
                {
                    GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderAuthorSurname, uiCultureCode)), _alertInfo.SearchInfo.AuthorText, emailHeaderTable);
                }
                if (string.Equals(_alertInfo.SearchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.SearchText))
                    {
                        GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderSearchedFor, uiCultureCode)), _alertInfo.SearchInfo.SearchText, emailHeaderTable);
                    }
                }
                else
                {
                    if (gezochtOp.Trim().Length > 0)
                    {
                        GetAlertEmailHeaderRow(string.Format(CultureInfo.InvariantCulture, "{0}:", TextResourceManager.GetResource(TextResourceKeys.AlertSenderSearchedFor, uiCultureCode)), gezochtOp, emailHeaderTable);
                    }
                }
            }
            var content = emailHeaderTable.ToHtmlString();
            return content;
        }

        /// <summary>
        /// Gets the alert email header row.
        /// </summary>
        /// <param name="label">The label.</param>
        /// <param name="value">The value.</param>
        /// <param name="tableTag">The table tag.</param>
        private void GetAlertEmailHeaderRow(string label, string value, HtmlTag tableTag)
        {
            const string fontFamily = "Arial, Helvetica, sans-serif";
            const string colorCode = "#333333";
            var spacerImgTag = new HtmlTag("img").Attr("src", _spacerImagePath).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0").Style("display", "block");
            var tableRow1 = new HtmlTag("tr");
            new HtmlTag("td", tableRow1).Attr("valign", "top").Attr("width", "17%").Style("font-family", fontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", colorCode).Style("text-align", "left").Text(label);
            new HtmlTag("td", tableRow1).Attr("valign", "top").Attr("width", "5%").Append(spacerImgTag.Attr("width", "1").Attr("height", "20"));
            new HtmlTag("td", tableRow1).Attr("valign", "top").Attr("width", "78%").Style("font-family", fontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", colorCode).Style("text-align", "left").Style("font-weight", "bold").AppendHtml(value);
            tableTag.Append(tableRow1);
            var tableRow2 = new HtmlTag("tr");
            new HtmlTag("td", tableRow2).Attr("valign", "top").Attr("height", "20px").Style("font-size", "0px").Style("line-height", "0px").Append(spacerImgTag.Attr("width", "20").Attr("height", "1"));
            tableTag.Append(tableRow2);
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
            if (objValue != null && objValue != DBNull.Value)
            {
                return System.Web.HttpUtility.HtmlEncode(objValue);
            }
            return string.Empty;
        }

        /// <summary>
        /// Determines whether [is shown advance message] [the specified alert information].
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns></returns>
        private static bool IsShownAdvanceMessage(Alert alertInfo)
        {
            bool isShowAdvMsg = !string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ComprehensiveSearchBreadcrumb);
            if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.SearchText))
            {
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.IsBooleanWildcard) || alertInfo.SearchInfo.IsExtended)
                {
                    isShowAdvMsg = true;
                }
            }
            else if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ComprehensiveSearchBreadcrumb) || !string.IsNullOrWhiteSpace(alertInfo.SearchInfo.DateFilterOption))
            {
                isShowAdvMsg = true;
            }
            return isShowAdvMsg;
        }

        #endregion
    }
}