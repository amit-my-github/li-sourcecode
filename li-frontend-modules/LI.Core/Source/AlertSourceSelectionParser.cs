using LI.Core.Common.Constants;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Core.Source
{
    /// <summary>
    /// Alert source selection parser
    /// </summary>
    public static class AlertSourceSelectionParser
    {
        #region Methods
        
        /// <summary>
        /// Parsers the specified selected title nodes.
        /// </summary>
        /// <param name="selectedTitleNodes">The selected title nodes.</param>
        /// <returns>Returns titles.</returns>
        public static ICollection<string> Parser(string selectedTitleNodes)
        {
            var titleNodesList = new List<string>();
            var pId = string.Empty;
            if (!string.IsNullOrWhiteSpace(selectedTitleNodes))
            {

                foreach (var temp in selectedTitleNodes.Trim().Split(Convert.ToChar(",", CultureInfo.InvariantCulture)).Select(titleNode => titleNode.Trim().Split(Convert.ToChar("|", CultureInfo.InvariantCulture))))
                {
                    if (temp.Length > 1)
                    {
                        pId = temp[1].Trim();
                        if (pId.Contains("_"))
                        {
                            pId = pId.Split(Convert.ToChar("_", CultureInfo.InvariantCulture))[1];
                        }
                    }
                    else if (temp.Length == 1)
                    {
                        pId = temp[0].Trim();
                        if (pId.Contains("_"))
                        {
                            pId = pId.Split(Convert.ToChar("_", CultureInfo.InvariantCulture))[1];
                        }
                    }
                    if (!titleNodesList.Contains(pId))
                    {
                        titleNodesList.Add(pId);
                    }
                }
            }
            return titleNodesList;
        }
        
        /// <summary>
        /// Gets the valid publication title.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title identifiers.</param>
        /// <returns>Returns valid publication ids</returns>
        public static ICollection<int> GetValidPublicationTitleIds(ICollection<string> publicationTitleIds)
        {
            return publicationTitleIds.Where(x => !string.IsNullOrWhiteSpace(x) && !string.Equals(x, InternalSource.GroupId, StringComparison.OrdinalIgnoreCase) && x.IsNumeric()).Select(x => Convert.ToInt32(x.Trim(), CultureInfo.InvariantCulture)).Where(x => x != InternalSource.Id).ToList();
        }

        /// <summary>
        /// Gets the publication title ids.
        /// </summary>
        /// <returns>Returns publication title ids.</returns>
        public static ICollection<int> GetPublicationTitleIds(string selectedTitleNodes)
        {
            return GetValidPublicationTitleIds(Parser(selectedTitleNodes));
        }

        #endregion
    }
}
