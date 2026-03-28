using LI.Web.Core.Annotations;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Model;
using LI.Web.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;

namespace LI.Web.Core.HtmlHelpers
{
    /// <summary>
    /// Class used for contain Custom control helper
    /// </summary>
    public static class HtmlControlHelper
    {
        #region Methods

        /// <summary>
        /// Customs the text box for.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>Returns Html string for TextBox.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MvcHtmlString CustomTextBoxFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper,
                                                                        Expression<Func<TModel, TProperty>> expression,
                                                                        object htmlAttributes)
        {
            var memberExpr = expression.Body as MemberExpression;
            var attributes = GetHtmlAttributes(htmlAttributes);
            if (memberExpr != null)
            {
                var maximumLength = memberExpr.Member.GetCustomAttributes(typeof(MaximumLengthAttribute), false).FirstOrDefault() as MaximumLengthAttribute;
                if (maximumLength != null)
                {
                    attributes.Add("maxlength", maximumLength.MaxLength);
                }
            }
            return htmlHelper.TextBoxFor(expression, attributes);
        }

        /// <summary>
        /// Customs the text area for.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>MvcHtmlString</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MvcHtmlString CustomTextAreaFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expression, object htmlAttributes)
        {
            var memberExpr = expression.Body as MemberExpression;
            var attributes = GetHtmlAttributes(htmlAttributes);
            if (memberExpr != null)
            {
                var maximumLength = memberExpr.Member.GetCustomAttributes(typeof(MaximumLengthAttribute), false).FirstOrDefault() as MaximumLengthAttribute;
                if (maximumLength != null)
                {
                    attributes.Add("maxlength", maximumLength.MaxLength);
                }
            }
            return htmlHelper.TextAreaFor(expression, attributes);
        }

        /// <summary>
        /// Customs the password for.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>MvcHtmlString</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MvcHtmlString CustomPasswordFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expression, object htmlAttributes)
        {
            var memberExpr = expression.Body as MemberExpression;
            var attributes = GetHtmlAttributes(htmlAttributes);
            if (memberExpr != null)
            {
                var maximumLength = memberExpr.Member.GetCustomAttributes(typeof(MaximumLengthAttribute), false).FirstOrDefault() as MaximumLengthAttribute;
                if (maximumLength != null)
                {
                    attributes.Add("maxlength", maximumLength.MaxLength);
                }
            }
            return htmlHelper.PasswordFor(expression, attributes);
        }


        /// <summary>
        /// Sets the focus to.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="html">The HTML.</param>
        /// <param name="expression">The expression.</param>
        /// <returns>Html string for set focus</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        public static MvcHtmlString SetFocusTo<TModel, TProperty>(this HtmlHelper<TModel> html, Expression<Func<TModel, TProperty>> expression)
        {
            var prop = ExpressionHelper.GetExpressionText(expression);
            return html.SetFocus(prop);
        }

        /// <summary>
        /// Sets the focus to.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>Html string for set focus</returns>
        public static MvcHtmlString SetFocusTo(this HtmlHelper html, string propertyName)
        {
            var prop = ExpressionHelper.GetExpressionText(propertyName);
            return html.SetFocus(prop);
        }

        /// <summary>
        /// The Light box link.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString LightBoxLink(this HtmlHelper htmlHelper, LightBoxLinkRequest request)
        {
            var builder = new TagBuilder("a");
            if (request.AllowHtml)
            {
                builder.InnerHtml = request.LinkText;
            }
            else
            {
                builder.SetInnerText(request.LinkText);
            }
            builder.Attributes.Add("href", "javascript:openLightBox('" + request.LightBoxId + "'," + request.LightBoxWidth.ToString(CultureInfo.InvariantCulture) + ",'" + request.LightBoxUrl + "','" + request.ParentId + "','" + request.ModelData + "');");
            builder.Attributes.Add("data-url", request.LightBoxUrl);
            builder.Attributes.Add("data-parentid", request.ParentId);
            if (request.HtmlAttributes != null)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(request.HtmlAttributes) as IDictionary<string, object>;
                builder.MergeAttributes(attributes);
            }
            return new MvcHtmlString(builder.ToString());
        }


        /// <summary>
        /// Sets the focus.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="property">The property.</param>
        /// <returns>Html string for set focus</returns>
        private static MvcHtmlString SetFocus(this HtmlHelper html, string property)
        {
            string id = html.ViewData.TemplateInfo.GetFullHtmlFieldId(property);
            var script = "<script type='text/javascript'>" +
                            "$(function() {" +
                                "$('#" + id + "').focus();" +
                            "});" +
                            "</script>";
            return MvcHtmlString.Create(script);
        }

        /// <summary>
        /// Checkboxes the tristate.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="checkBoxData">The checkbox data.</param>
        /// <param name="modelPrefix">The model prefix.</param>
        /// <param name="dataIndex">Index of the data.</param>
        /// <param name="htmlAttributesForAnchor">The HTML attributes for image.</param>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString CheckBoxTristate(this HtmlHelper htmlHelper, TristateCheckBox checkBoxData, string modelPrefix, int dataIndex, object htmlAttributesForAnchor)
        {
            var cssName = "checked" + checkBoxData.State.ToString(CultureInfo.InvariantCulture);
            var tagAnchor = new TagBuilder("a");
            if (htmlAttributesForAnchor != null) //Code sequence matters (for example, if ID is provided as input attribute!)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributesForAnchor) as IDictionary<string, object>;
                tagAnchor.MergeAttributes(attributes);
            }
            tagAnchor.MergeAttribute("id", TagBuilder.CreateSanitizedId(modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].State_a"), true);
            tagAnchor.MergeAttribute("class", "tristatechk " + cssName);
            tagAnchor.Attributes.Add("onclick", "clickChk(this);");
            tagAnchor.SetInnerText(checkBoxData.Text);
            var tagHiddenText = new TagBuilder("input");
            tagHiddenText.MergeAttribute("id", TagBuilder.CreateSanitizedId(modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].Text"), true);
            tagHiddenText.MergeAttribute("name", modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].Text", true);
            tagHiddenText.Attributes.Add("type", "hidden");
            tagHiddenText.Attributes.Add("value", checkBoxData.Text);
            var tagHiddenValue = new TagBuilder("input");
            tagHiddenValue.MergeAttribute("id", TagBuilder.CreateSanitizedId(modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].Value"), true);
            tagHiddenValue.MergeAttribute("name", modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].Value", true);
            tagHiddenValue.Attributes.Add("type", "hidden");
            tagHiddenValue.Attributes.Add("value", checkBoxData.Value);
            var tagHiddenState = new TagBuilder("input");
            tagHiddenState.MergeAttribute("id", TagBuilder.CreateSanitizedId(modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].State"), true);
            tagHiddenState.MergeAttribute("name", modelPrefix + "[" + dataIndex.ToString(CultureInfo.InvariantCulture) + "].State", true);
            tagHiddenState.Attributes.Add("type", "hidden");
            tagHiddenState.Attributes.Add("value", checkBoxData.State.ToString(CultureInfo.InvariantCulture));
            var finalHtml = tagAnchor.ToString(TagRenderMode.Normal) + tagHiddenText.ToString(TagRenderMode.SelfClosing) + tagHiddenValue.ToString(TagRenderMode.SelfClosing) + tagHiddenState.ToString(TagRenderMode.SelfClosing);
            return new MvcHtmlString(finalHtml);
        }

        /// <summary>
        /// Checkboxes the tristate for.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="html">The HTML.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MvcHtmlString CheckBoxTristateFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes)
        {
            var fieldName = ExpressionHelper.GetExpressionText(expression);
            var fullBindingName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(fieldName);
            var fieldId = TagBuilder.CreateSanitizedId(fullBindingName);
            var metadata = ModelMetadata.FromLambdaExpression(expression, html.ViewData);
            var state = metadata.Model ?? "0";
            var cssName = "checked" + state;
            var tagAnchor = new TagBuilder("a");
            if (htmlAttributes != null) //Code sequence matters (for example, if ID is provided as input attribute!)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes) as IDictionary<string, object>;
                tagAnchor.MergeAttributes(attributes);
            }
            tagAnchor.MergeAttribute("id", TagBuilder.CreateSanitizedId(fieldId + "_a"), true);
            tagAnchor.MergeAttribute("class", "tristatechk " + cssName);
            tagAnchor.Attributes.Add("onclick", "clickChk(this);");
            tagAnchor.SetInnerText(metadata.DisplayName);
            var tagHiddenState = new TagBuilder("input");
            tagHiddenState.MergeAttribute("id", TagBuilder.CreateSanitizedId(fieldId), true);
            tagHiddenState.MergeAttribute("name", fullBindingName, true);
            tagHiddenState.Attributes.Add("type", "hidden");
            tagHiddenState.Attributes.Add("value", state.ToString());
            var finalHtml = tagAnchor.ToString(TagRenderMode.Normal) + tagHiddenState.ToString(TagRenderMode.SelfClosing);
            return new MvcHtmlString(finalHtml);
        }

        /// <summary>
        /// Customs the anti forgery token.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString CustomAntiForgeryToken(this HtmlHelper htmlHelper)
        {
            string cookieToken, formToken;
            AntiForgery.GetTokens(null, out cookieToken, out formToken);
            var antiForgeryValue = cookieToken + ":" + formToken;
            var antiForgeryControl = "<input id=\"antiForgeryToken\" type=\"hidden\" value=" + antiForgeryValue + " />";
            return new MvcHtmlString(antiForgeryControl);
        }

        /// <summary>
        /// The CK editor for.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <param name="settings">The settings.</param>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        // ReSharper disable InconsistentNaming
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MvcHtmlString CKEditorFor<TModel, TProperty>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expression, object htmlAttributes, string settings)
        // ReSharper restore InconsistentNaming
        {
            var fieldName = ExpressionHelper.GetExpressionText(expression);
            var fullBindingName = htmlHelper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(fieldName);
            var attributes = (IDictionary<string, object>)new RouteValueDictionary(htmlAttributes);
            var script = "<script type='text/javascript'>" +
                            "$(function() {" +
                            "$('#" + fullBindingName + "').ckeditor(" + (string.IsNullOrWhiteSpace(settings) ? string.Empty : settings) + ");" +
                            "});" +
                            "</script>";
            return MvcHtmlString.Create(htmlHelper.TextAreaFor(expression, attributes).ToHtmlString() + script);

        }

        /// <summary>
        /// Renders the partial view for light box header
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="titleText">The title text.</param>
        /// <param name="cssClass">The CSS class.</param>
        /// <returns>
        /// Return lightbox header partial view
        /// </returns>
        public static MvcHtmlString LightBoxHeader(this HtmlHelper htmlHelper, string titleText, string cssClass)
        {
            var lightBoxViewModel = new FrontEndLightBoxViewModel
            {
                TitleText = titleText,
                CssClass = cssClass
            };
            return htmlHelper.Partial(PartialViewPath.LightBoxHeader, lightBoxViewModel);
        }


        /// <summary>
        /// Renders the partial view for light box header
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="titleText">The title text.</param>
        /// <param name="cssClass">The CSS class.</param>
        /// <param name="divId">The div identifier.</param>
        /// <returns>
        /// Return lightbox header partial view
        /// </returns>
        public static MvcHtmlString LightBoxHeader(this HtmlHelper htmlHelper, string titleText, string cssClass, string divId)
        {
            var lightBoxViewModel = new FrontEndLightBoxViewModel
            {
                TitleText = titleText,
                CssClass = cssClass,
                DivId = divId
            };
            return htmlHelper.Partial(PartialViewPath.LightBoxHeader, lightBoxViewModel);
        }

        /// <summary>
        /// Display Message bar.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>
        /// Returns message bar div
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString MessageBar(this HtmlHelper htmlHelper, MessageType messageType, string message, object htmlAttributes)
        {
            var builder = new TagBuilder("div");
            var imagePath = CommonFunction.GetCommonImagePath("error.png");
            if (messageType == MessageType.Success)
            {
                imagePath = CommonFunction.GetCommonImagePath("message-ok.png");
            }
            builder.InnerHtml = "<img src=" + imagePath + " alt='' /><span>" + message + "</span>";
            if (htmlAttributes != null)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes) as IDictionary<string, object>;
                builder.MergeAttributes(attributes);
            }
            return new MvcHtmlString(builder.ToString());
        }

        /// <summary>
        /// PHPs the message bar.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>Returns message bar div</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString PhpMessageBar(this HtmlHelper htmlHelper, MessageType messageType, string message, object htmlAttributes)
        {
            var builder = new TagBuilder("div");
            var messageIcon = messageType == MessageType.Success ? "ic-circle-check-filled" : "ic-caution-filled";
            builder.InnerHtml = "<div class=" + messageIcon + "></div><span>" + message + "</span>";
            if (htmlAttributes != null)
            {
                var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes) as IDictionary<string, object>;
                builder.MergeAttributes(attributes);
            }
            return new MvcHtmlString(builder.ToString());
        }

        /// <summary>
        /// Adds the theme.
        /// </summary>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        public static MvcHtmlString AddTheme()
        {
            var subSiteCode = SubSiteManager.GetSubSiteCode();
            var primaryThemeColor = ThemeManager.GetPrimaryThemeColor(SessionManager.PrimaryThemeColor, subSiteCode);
            var secondaryThemeColor = ThemeManager.GetSecondaryThemeColor(SessionManager.SecondaryThemeColor, subSiteCode);
            var secondaryThemeForeColor = ThemeManager.GetSecondaryThemeForeColor(SessionManager.SecondaryThemeForeColor, subSiteCode);
            var css = "<style type='text/css'> " +
                         ".c-primary { color: " + primaryThemeColor + "; }" +
                         ".c-secondary { color: " + secondaryThemeForeColor + " !important; }" +
                         ".c-secondary-bg-as-forecolor { color: " + secondaryThemeColor + "; }" +
                         ".c-primary-bg-as-forecolor { color: " + primaryThemeColor + " !important; }" +
                         ".bg-primary { background-color: " + primaryThemeColor + "; }" +
                         ".bg-secondary { background-color: " + secondaryThemeColor + "; }" +
                         ".bg-secondary-imp { background-color: " + secondaryThemeColor + " !important; }" +
                         ".brdc-primary { border-color: " + primaryThemeColor + "; }" +
                         ".brdc-secondary { border-color: " + secondaryThemeColor + "; }" +
                         ".brdc-right-primary { border-right-color: " + primaryThemeColor + "; } " +
                         ".brdc-right-secondary { border-right-color : " + secondaryThemeColor + "; }" +
                         ".brdc-left-primary { border-left-color: " + primaryThemeColor + "; } " +
                         ".brdc-left-secondary { border-left-color : " + secondaryThemeColor + "; }" +
                         ".brdc-top-primary { border-top-color : " + primaryThemeColor + "; } " +
                         ".brdc-top-secondary { border-top-color : " + secondaryThemeColor + "; }" +
                         ".brdc-bottom-primary { border-bottom-color : " + primaryThemeColor + "; } " +
                         ".brdc-bottom-secondary { border-bottom-color : " + secondaryThemeColor + "; }" +
                         ".c-primary-imp { color : " + primaryThemeColor + "!important; }" +
                         ".bg-primary-imp { background-color : " + primaryThemeColor + "!important; }" +
                         "a.bg-primary-link:hover { background-color : " + primaryThemeColor + " }" +
                         "a.c-primary-link:hover, a.c-primary:hover { color : " + primaryThemeColor + " }" +
                         ".bg-primary-active a { background-color : " + primaryThemeColor + "!important; }" +
                         ".bg-primary-child > *:hover { background-color : " + primaryThemeColor + "!important; }" +
                         ".search-relevant { border-color:" + primaryThemeColor + "!important; }" +
                         ".search-relevant .view-more { background:" + primaryThemeColor + "!important; }" +
                         "@media screen and (max-width:767px) { .bg-primary-mobile  { background-color: " + primaryThemeColor + "; } }" +
                         "@media screen and (min-width: 768px) { .brdc-bottom-primary-not-mobile { border-bottom-color: " + primaryThemeColor + "; } }" +
                         "@media screen and (max-width:1024px) { .bg-primary-mobile-tablet { background-color: " + primaryThemeColor + "; } }" +
                         "@media screen and (-webkit-min-device-pixel-ratio:0) { ::i-block-chrome, .menu-top-bar { background : " + primaryThemeColor + " } }" +
                         "</style>";
            return MvcHtmlString.Create(css);
        }

        /// <summary>
        /// Gets the HTML attributes.
        /// </summary>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>
        /// Returns Route value dictionary
        /// </returns>
        private static RouteValueDictionary GetHtmlAttributes(object htmlAttributes)
        {
            var attributes = new RouteValueDictionary();
            if (htmlAttributes != null)
            {
                foreach (System.ComponentModel.PropertyDescriptor property in System.ComponentModel.TypeDescriptor.GetProperties(htmlAttributes))
                {
                    attributes.Add(property.Name.Replace('_', '-'), property.GetValue(htmlAttributes));
                }
            }
            return attributes;
        }

        /// <summary>
        /// Menus the action link.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="linkText">The link text.</param>
        /// <param name="actionName">Name of the action.</param>
        /// <param name="controllerName">Name of the controller.</param>
        /// <param name="routeValues">The route values.</param>
        /// <param name="htmlAttributes">The HTML attributes.</param>
        /// <returns>
        /// Returns MVC HTML string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "htmlHelper")]
        public static MvcHtmlString MenuActionLink(this HtmlHelper htmlHelper, string linkText, string actionName, string controllerName, object routeValues, object htmlAttributes)
        {
            var builder = new TagBuilder("a");
            if (htmlHelper != null)
            {
                var urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext);
                builder.MergeAttribute("href", urlHelper.Action(actionName, controllerName, routeValues));
                if (htmlAttributes != null)
                {
                    var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes) as IDictionary<string, object>;
                    if (attributes.ContainsKey("class"))
                    {
                        var rightInnerClass = attributes["class"] as string;
                        builder.InnerHtml = string.Format(CultureInfo.InvariantCulture, "{0}{1}", "<span class='" + rightInnerClass + "'></span>", linkText);
                        attributes.Remove("class");
                    }
                    builder.MergeAttributes(attributes);
                }
            }
            return new MvcHtmlString(builder.ToString());
        }

        #endregion
    }
}