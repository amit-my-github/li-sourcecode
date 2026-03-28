using AutoMapper;
using LI.Core.Database.Tables;
using LI.Data.Repository.User;
using System;
using System.Linq;
using RecentSearch = LI.Model.BusinessModel.User.RecentSearch;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Recent search management class.
    /// </summary>
    public class RecentSearchManagement : BusinessBase, IRecentSearchManagement
    {
        #region Member variables

        /// <summary>
        /// The recent search repository
        /// </summary>
        private readonly IRecentSearchRepository _recentSearchRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RecentSearchManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        public RecentSearchManagement(string subSiteCode, IRecentSearchRepository recentSearchRepository)
        {
            _recentSearchRepository = recentSearchRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Inserts the recent search.
        /// </summary>
        /// <param name="recentSearchData">The recent search data.</param>
        /// <param name="maximumSearch">The maximum search.</param>
        public void InsertRecentSearch(RecentSearch recentSearchData, int maximumSearch)
        {
            if (recentSearchData == null || string.IsNullOrWhiteSpace(recentSearchData.SearchText) || recentSearchData.SearchText.Length > RecentSearches.SearchText)
            {
                return;
            }
            var recentSearch = Mapper.Map<RecentSearch, LI.Data.Entity.RecentSearch>(recentSearchData);
            var recentSearches = _recentSearchRepository.GetRecentSearches(recentSearch.UserID);
            var duplicateSearch = recentSearches != null && recentSearches.Count > 0 ? recentSearches.FirstOrDefault(x => string.Equals(x.SearchText, recentSearch.SearchText, StringComparison.Ordinal)) : null;
            if (duplicateSearch != null)
            {
                _recentSearchRepository.UpdateDuplicateSearch(duplicateSearch.ID);
            } 
            else if (recentSearches != null && recentSearches.Count >= maximumSearch)
            {
                if (recentSearches.Count > maximumSearch)
                {
                    _recentSearchRepository.DeleteOldestSearch(recentSearch.UserID, maximumSearch);
                }
                _recentSearchRepository.UpdateOldestSearch(recentSearch);
            }
            else
            {
                _recentSearchRepository.Save(recentSearch);
            }
        }

        #endregion
    }
}
