using LI.Core.Common.Constants;
using LI.Resources.Localization;
using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// SourceUtility class 
    /// </summary>
    public static class SourceUtility
    {
        /// <summary>
        /// Gets the source types text.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns></returns>
        public static Dictionary<string, string> GetSourceTypesText(string cultureCode)
        {
            return new Dictionary<string, string>{
                {SourceType.Digibieb, TextResourceManager.GetResource(TextResourceKeys.SourceTypeDigibieb, cultureCode)},
                {SourceType.Book, TextResourceManager.GetResource(TextResourceKeys.SourceTypeBook, cultureCode)},
                {SourceType.Journal, TextResourceManager.GetResource(TextResourceKeys.SourceTypeJournal, cultureCode)},
                {SourceType.ReferenceGuide, TextResourceManager.GetResource(TextResourceKeys.SourceTypeReferenceGuide, cultureCode)},
                {SourceType.Comment,TextResourceManager.GetResource(TextResourceKeys.SourceTypeComment, cultureCode)},
                {SourceType.Government, TextResourceManager.GetResource(TextResourceKeys.SourceTypeGovernment, cultureCode)},
                {SourceType.Tool, TextResourceManager.GetResource(TextResourceKeys.SourceTypeTool, cultureCode)},
                {SourceType.Newsletter, TextResourceManager.GetResource(TextResourceKeys.SourceTypeNewsletter, cultureCode)},
                {SourceType.Blog, TextResourceManager.GetResource(TextResourceKeys.SourceTypeBlog, cultureCode)},
                {SourceType.Website, TextResourceManager.GetResource(TextResourceKeys.SourceTypeWebsite, cultureCode)},
                {SourceType.Model, TextResourceManager.GetResource(TextResourceKeys.SourceTypeModel, cultureCode)},
                {SourceType.Internal, TextResourceManager.GetResource(TextResourceKeys.SourceTypeInternal, cultureCode)},
                {SourceType.Other, TextResourceManager.GetResource(TextResourceKeys.SourceTypeOther, cultureCode)},
                {SourceType.Collection, TextResourceManager.GetResource(TextResourceKeys.SourceTypeCollection, cultureCode)}
            };
        }

        /// <summary>
        /// Gets the text.
        /// </summary>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns text.
        /// </returns>
        public static string GetText(string sourceType, string cultureCode)
        {
            var data = GetSourceTypesText(cultureCode);
            return !string.IsNullOrWhiteSpace(sourceType) && data.ContainsKey(sourceType) ? data[sourceType] : string.Empty;
        }

    }
}