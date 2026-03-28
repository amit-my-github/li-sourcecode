using LI.Core.Solr.Field;
using System.Collections.Generic;

namespace LI.Core.Search.Navigation
{
    /// <summary>
    /// Group sorting priority class
    /// </summary>
    public static class GroupSortingPriority
    {
        #region Member variables

        /// <summary>
        /// The sorting priority
        /// </summary>
        private static readonly Dictionary<string, int> SortingPriority = new Dictionary<string, int>
        {
            {CustomNavigations.DossierTags, -1},
            {CustomNavigations.CustomFilters, 0},
            {CustomNavigations.DocumentLink, 1},
            {SearchIndex.ParlDossierNumber, 10},
            {SearchIndex.JurisdictionHf, 51},
            {SearchIndex.JurisdictionHfDutchBelgium, 51},
            {SearchIndex.JurisdictionHfFrenchBelgium, 51},
            {SearchIndex.IssuingInstitutionHf, 52},
            {SearchIndex.IssuingInstitutionHfDutchBelgium, 52},
            {SearchIndex.IssuingInstitutionHfFrenchBelgium, 52},
            {SearchIndex.SourceHf, 53},
            {SearchIndex.SourceHfDutchBelgium, 53},
            {SearchIndex.SourceHfFrenchBelgium, 53},
            {SearchIndex.Annotated, 54},
            {SearchIndex.LawArea, 55},
            {SearchIndex.LawAreaDutchBelgium, 55},
            {SearchIndex.LawAreaFrenchBelgium, 55},
            {SearchIndex.Topic, 56},
            {SearchIndex.TopicDutchBelgium, 56},
            {SearchIndex.TopicFrenchBelgium, 56},
            {SearchIndex.CategoriesHf, 57},
            {SearchIndex.CategoriesHfDutchBelgium, 57},
            {SearchIndex.CategoriesHfFrenchBelgium, 57},
            {SearchIndex.Status, 58},
            {SearchIndex.StatusDutchBelgium, 58},
            {SearchIndex.StatusFrenchBelgium, 58},
            {SearchIndex.Authors, 59},
            {SearchIndex.Publisher, 60},
            {CustomNavigations.PublicationYearGroup, 61},
            {CustomNavigations.PublicationDateYear, 62}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sorting priority.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        public static int GetSortingPriority(string group)
        {
            return SortingPriority.ContainsKey(group) ? SortingPriority[group] : 0;
        }

        #endregion

    }
}
