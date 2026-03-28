using HtmlTags;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.HelpCenter.Email
{
    /// <summary>
    /// Help center html generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IHelpCenterHtmlGenerator" />
    public class HelpCenterHtmlGenerator : BusinessBase, IHelpCenterHtmlGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterHtmlGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public HelpCenterHtmlGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified help center details.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <returns>
        /// Returns email html provider
        /// </returns>
        public EmailHtmlProvider Generate(DataSet helpCenterDetails)
        {
            var emailHtmlProvider = new EmailHtmlProvider();
            if (helpCenterDetails != null && helpCenterDetails.HasData())
            {
                var firstRow = helpCenterDetails.Tables[0].Rows[0];
                if (firstRow.Field<bool>("IsTopic"))
                {
                    emailHtmlProvider = ConstructTopics(helpCenterDetails, UiCultureCode);
                }
                else if (!firstRow.Field<bool>("IsTopic") && firstRow.Field<bool>("IsSubtopic"))
                {
                    emailHtmlProvider = ConstructSubtopics(helpCenterDetails, UiCultureCode);
                }
                else if (!firstRow.Field<bool>("IsTopic") && !firstRow.Field<bool>("IsSubtopic") && firstRow.Field<bool>("IsStep"))
                {
                    emailHtmlProvider = ConstructSteps(helpCenterDetails, UiCultureCode);
                }
            }
            return emailHtmlProvider;
        }

        /// <summary>
        /// Constructs the topics.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns email html provider
        /// </returns>
        private static EmailHtmlProvider ConstructTopics(DataSet helpCenterDetails, string uiCultureCode)
        {
            var topicEmailHtmlProvider = new EmailHtmlProvider();
            var distinctTopicIds = helpCenterDetails.Tables[0].DefaultView.ToTable(true, "TopicId");
            foreach (var topicsDataRows in from DataRow topic in distinctTopicIds.Rows select helpCenterDetails.Tables[0].Select("TopicId = " + topic.Field<long>("TopicId").ToString(CultureInfo.InvariantCulture) + ""))
            {
                var topicEmailHtmlDetails = new EmailHtmlDetails { HtmlTitle = topicsDataRows[0].Field<string>("TopicTitle") };
                var html = new StringBuilder();
                html.Append(GenerateTopicHtml(topicsDataRows, uiCultureCode).ToHtmlString());
                topicEmailHtmlDetails.GeneratedHtml = html.ToString();
                topicEmailHtmlProvider.GeneratedHtmlList.Add(topicEmailHtmlDetails);
            }
            return topicEmailHtmlProvider;
        }

        /// <summary>
        /// Constructs the subtopics.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns email html provider
        /// </returns>
        private static EmailHtmlProvider ConstructSubtopics(DataSet helpCenterDetails, string uiCultureCode)
        {
            var subtopicEmailHtmlProvider = new EmailHtmlProvider();
            var distinctSubtopicIds = helpCenterDetails.Tables[0].DefaultView.ToTable(true, "SubtopicId");
            foreach (var subtopicsDataRows in from DataRow item in distinctSubtopicIds.Rows select helpCenterDetails.Tables[0].Select("SubtopicId = " + item.Field<long>("SubtopicId").ToString(CultureInfo.InvariantCulture) + ""))
            {
                var emailHtmlDetails = new EmailHtmlDetails { HtmlTitle = subtopicsDataRows[0].Field<string>("SubtopicTitle") };
                var html = new StringBuilder();
                html.Append(GenerateSubtopicHtml(subtopicsDataRows, true, false, uiCultureCode).ToHtmlString());
                emailHtmlDetails.GeneratedHtml = html.ToString();
                subtopicEmailHtmlProvider.GeneratedHtmlList.Add(emailHtmlDetails);
            }
            return subtopicEmailHtmlProvider;
        }

        /// <summary>
        /// Constructs the steps.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns email html provider
        /// </returns>
        private static EmailHtmlProvider ConstructSteps(DataSet helpCenterDetails, string uiCultureCode)
        {
            var html = new StringBuilder();
            var stepEmailHtmlDetail = new EmailHtmlDetails { HtmlTitle = string.Concat(helpCenterDetails.Tables[0].Rows[0].Field<string>("SubtopicTitle"), " ", TextResourceManager.GetResource(TextResourceKeys.HelpCenterSteps, uiCultureCode)) };
            html.Append(GenerateStepHtml(helpCenterDetails.Tables[0], stepEmailHtmlDetail.HtmlTitle, true).ToHtmlString());
            stepEmailHtmlDetail.GeneratedHtml = html.ToString();
            var emailHtmlProvider = new EmailHtmlProvider();
            emailHtmlProvider.GeneratedHtmlList.Add(stepEmailHtmlDetail);
            return emailHtmlProvider;
        }

        /// <summary>
        /// Generates the topic HTML.
        /// </summary>
        /// <param name="topicsDetails">The topics details.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns topic Html.
        /// </returns>
        private static HtmlTag GenerateTopicHtml(IReadOnlyList<DataRow> topicsDetails, string uiCultureCode)
        {
            var topicMainDiv = new HtmlTag("div");
            var topicDiv = GenerateParentDiv();
            if (topicsDetails.Count > 0)
            {
                var topicInfo = topicsDetails[0];
                topicDiv.Add("span").Text(topicInfo.Field<string>("TopicTitle"));
                topicDiv.Append(GenerateHtmlForDescription(topicInfo.Field<string>("TopicDescription")));
                if (topicInfo.Field<bool>("IsSubtopic"))
                {
                    var rowNumber = 0;
                    var subtopicDetailTable = topicsDetails.CopyToDataTable();
                    var distinctSubtopicIds = subtopicDetailTable.DefaultView.ToTable(true, "SubtopicId");
                    foreach (var subtopicsDetails in from DataRow item in distinctSubtopicIds.Rows select subtopicDetailTable.Select("SubtopicId = " + item.Field<long>("SubtopicId").ToString(CultureInfo.InvariantCulture) + ""))
                    {
                        rowNumber++;
                        topicDiv.Append(GenerateSubtopicHtml(subtopicsDetails, false, rowNumber < distinctSubtopicIds.Rows.Count, uiCultureCode));
                    }
                }
            }
            topicMainDiv.Append(topicDiv);
            return topicMainDiv;
        }

        /// <summary>
        /// Generates the subtopic HTML.
        /// </summary>
        /// <param name="subtopicsDetails">The subtopics details.</param>
        /// <param name="isSeparate">if set to <c>true</c> [is separate].</param>
        /// <param name="isHorizontalLine">if set to <c>true</c> [is horizontal line].</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns subtopic Html.
        /// </returns>
        private static HtmlTag GenerateSubtopicHtml(IReadOnlyList<DataRow> subtopicsDetails, bool isSeparate, bool isHorizontalLine, string uiCultureCode)
        {
            var subtopicMainDiv = new HtmlTag("div");
            var subtopicDiv = isSeparate ? GenerateParentDiv() : GenerateChildSubtopicDiv();
            if (subtopicsDetails.Count > 0)
            {
                var subtopicInfo = subtopicsDetails[0];
                if (!string.IsNullOrWhiteSpace(subtopicInfo.Field<string>("SubtopicUrl")))
                {
                    subtopicDiv.Add("a").Attr("href", subtopicInfo.Field<string>("SubtopicUrl")).Text(subtopicInfo.Field<string>("SubtopicTitle"));
                }
                else
                {
                    subtopicDiv.Add("span").Text(subtopicInfo.Field<string>("SubtopicTitle"));
                }
                subtopicDiv.Append(GenerateHtmlForDescription(subtopicInfo.Field<string>("SubtopicDescription")));
                if (subtopicInfo.Field<bool>("IsStep"))
                {
                    subtopicDiv.Append(GenerateStepHtml(subtopicsDetails.CopyToDataTable(), TextResourceManager.GetResource(TextResourceKeys.HelpCenterSteps, uiCultureCode), false));
                }
            }
            if (isHorizontalLine)
            {
                subtopicDiv.Append(new HtmlTag("hr"));
            }
            subtopicMainDiv.Append(subtopicDiv);
            return subtopicMainDiv;
        }

        /// <summary>
        /// Generates the step HTML.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="subtopicTitle">The subtopic title.</param>
        /// <param name="isSeparate">if set to <c>true</c> [is separate].</param>
        /// <returns>
        /// Returns step Html.
        /// </returns>
        private static HtmlTag GenerateStepHtml(DataTable helpCenterDetails, string subtopicTitle, bool isSeparate)
        {
            var stepDiv = isSeparate ? GenerateParentDiv() : GenerateChildStepDiv();
            stepDiv.Text(subtopicTitle);
            stepDiv.Append(GenerateOrderList(helpCenterDetails));
            return stepDiv;
        }

        /// <summary>
        /// Generates the order list.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <returns>Return HTML of orderlist element(ol).</returns>
        private static HtmlTag GenerateOrderList(DataTable helpCenterDetails)
        {
            var stepOrderList = new HtmlTag("ol");
            stepOrderList.AddClass("stepOl");
            foreach (DataRow item in helpCenterDetails.Rows)
            {
                var stepListItem = new HtmlTag("li");
                stepListItem.AddClass("stepLi");
                stepListItem.AppendHtml(item.Field<string>("StepDescription"));
                if (item.Field<byte[]>("StepImage") != null && item.Field<string>("StepImageContentType") != null)
                {
                    stepListItem.Append(new BrTag());
                    stepListItem.Append(GetStepImage(item.Field<byte[]>("StepImage"), item.Field<string>("StepImageContentType")));
                }
                if (helpCenterDetails.Rows.IndexOf(item) < helpCenterDetails.Rows.Count - 1)
                {
                    stepListItem.Append(new HtmlTag("hr"));
                }
                stepOrderList.Append(stepListItem);
            }
            return stepOrderList;
        }

        /// <summary>
        /// Generates the parent div.
        /// </summary>
        /// <returns>Return HTML of main div</returns>
        private static HtmlTag GenerateParentDiv()
        {
            var mainDiv = new HtmlTag("div");
            mainDiv.AddClass("topicDiv");
            return mainDiv;
        }

        /// <summary>
        /// Generates the child subtopic div.
        /// </summary>
        /// <returns>Return HTML of child subtopic div</returns>
        private static HtmlTag GenerateChildSubtopicDiv()
        {
            var childSubtopic = new HtmlTag("div");
            childSubtopic.AddClass("subtopicDiv");
            return childSubtopic;
        }

        /// <summary>
        /// Generates the child step div.
        /// </summary>
        /// <returns>Return HTML of child step div.</returns>
        private static HtmlTag GenerateChildStepDiv()
        {
            var childStepDiv = new HtmlTag("div");
            childStepDiv.AddClass("stepDiv");
            return childStepDiv;
        }

        /// <summary>
        /// Generates the HTML for description.
        /// </summary>
        /// <param name="description">The description.</param>
        /// <returns>
        /// Return HTML of description
        /// </returns>
        private static HtmlTag GenerateHtmlForDescription(string description)
        {
            var descriptionDiv = new HtmlTag("div");
            descriptionDiv.AddClass("descriptionDiv");
            descriptionDiv.Add("span").AppendHtml(description);
            return descriptionDiv;
        }

        /// <summary>
        /// Gets the step image.
        /// </summary>
        /// <param name="imageBinary">The image binary.</param>
        /// <param name="fileExtension">The file extension.</param>
        /// <returns>Return HTML of image</returns>
        private static HtmlTag GetStepImage(byte[] imageBinary, string fileExtension)
        {
            var stepImage = new HtmlTag("img");
            var imageUrl = "data:" + fileExtension + ";base64," + ConvertStepImageToBase64String(imageBinary);
            stepImage.Attr("src", imageUrl).Attr("alt", string.Empty).Attr("border", "0");
            return stepImage;
        }

        /// <summary>
        /// Converts the step image to base64 string.
        /// </summary>
        /// <param name="bytes">The bytes.</param>
        /// <returns> Return base64string. </returns>
        private static string ConvertStepImageToBase64String(byte[] bytes)
        {
            return Convert.ToBase64String(bytes, 0, bytes.Length);
        }

        #endregion
    }
}
