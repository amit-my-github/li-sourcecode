using LI.BusinessLayer.Cache;
using LI.Core.Solr.Field;
using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Access code optimizer class
    /// </summary>
    public class AccessCodeOptimizer : BusinessBase, IAccessCodeOptimizer
    {
        #region Member variables

        /// <summary>
        /// The query values
        /// </summary>
        private List<FieldValue> _queryValues;

        /// <summary>
        /// The all access code
        /// </summary>
        private DataSet _allAccessCode;

        /// <summary>
        /// The access code table
        /// </summary>
        private DataTable _accessCodeTable;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeOptimizer" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        public AccessCodeOptimizer(string subSiteCode, IAccessCodeCache accessCodeCache)
        {
            _accessCodeCache = accessCodeCache;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Optimizes the specified access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        public ISolrQuery Optimize(int companyId, ICollection<string> accessCodes)
        {
            _queryValues = new List<FieldValue>();
            if (accessCodes != null && accessCodes.Count > 0)
            {
                _accessCodeTable = GetTable();
                var internalContentAccessCode = AccessCodeProvider.GetInternalContentAccessCode(companyId, SubSiteCode);
                var libraryCatalogAccessCode = AccessCodeProvider.GetLibraryCatalogAccessCode(companyId, SubSiteCode);
                foreach (var accessCode in accessCodes)
                {
                    if (accessCode.Trim().StartsWith("_", StringComparison.Ordinal) || string.Equals(accessCode.Trim(), internalContentAccessCode, StringComparison.Ordinal) || string.Equals(accessCode.Trim(), libraryCatalogAccessCode, StringComparison.Ordinal))
                    {
                        _queryValues.Add(new FieldValue(accessCode));
                    }
                    else
                    {
                        var row = _accessCodeTable.NewRow();
                        row["AccessCode"] = accessCode.Trim();
                        _accessCodeTable.Rows.Add(row);
                    }
                }
                if (_accessCodeTable.Rows.Count > 0)
                {
                    Process();
                }
            }
            return _queryValues.Count > 0 ? new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, _queryValues) : null;
        }

        /// <summary>
        /// Processes the specified access code table.
        /// </summary>
        private void Process()
        {
            _allAccessCode = _accessCodeCache.GetAllAccessCode();
            if (_allAccessCode != null && _allAccessCode.Tables.Count > 0 && _allAccessCode.Tables[0].Rows.Count > 0)
            {
                var result = (from dr in _accessCodeTable.AsEnumerable() group dr by dr.Field<string>("AccessCode").Trim().Split(Convert.ToChar("_", CultureInfo.InvariantCulture)).Length - 1 into newGroup select newGroup).ToList();
                var maxUnderscores = result.Max(g => g.Key);
                ProcessWithoutUnderscoreAccessCode(result);

                ProcessAccessCode(maxUnderscores);
            }
        }

        /// <summary>
        /// Processes the access code.
        /// </summary>
        /// <param name="maxUnderscores">The maximum underscores.</param>
        private void ProcessAccessCode(int maxUnderscores)
        {
            for (var count = 1; count <= maxUnderscores; count++)
            {
                var userResult = (from dr in _accessCodeTable.AsEnumerable() group dr by GetBreak(dr.Field<string>("AccessCode").Trim(), "_", count) into newGroup select newGroup).ToList();
                var allResult = (from dr in _allAccessCode.Tables[0].AsEnumerable() group dr by GetBreak(dr.Field<string>("AccessCode").Trim(), "_", count) into newGroup select newGroup).ToList();
                if (userResult.Count > 0 && allResult.Count > 0)
                {
                    foreach (var userResultItem in userResult)
                    {
                        var breakPrefix = userResultItem.Key;
                        var matchResult = allResult.Find(item => string.Equals(item.Key, breakPrefix, StringComparison.OrdinalIgnoreCase));
                        if (matchResult != null && matchResult.Count() == userResultItem.Count() && matchResult.Count() != 1)
                        {
                            _queryValues.Add(breakPrefix.EndsWith("_", StringComparison.Ordinal) ? new FieldValue(breakPrefix + "*", false) {EscapeType = SpecialCharacterEscapeType.BooleanQuery} : new FieldValue(breakPrefix));
                            RemoveRecord(breakPrefix);
                        }
                    }
                    if (count == maxUnderscores)
                    {
                        _queryValues.AddRange(_accessCodeTable.AsEnumerable().Select(dr => new FieldValue(dr.Field<string>("AccessCode"))).ToList());
                    }
                }
            }
        }

        /// <summary>
        /// Removes the record.
        /// </summary>
        /// <param name="breakPrefix">The break prefix.</param>
        private void RemoveRecord(string breakPrefix)
        {
            var rowsToDelete = _accessCodeTable.AsEnumerable().Where(dr => dr.Field<string>("AccessCode").StartsWith(breakPrefix, StringComparison.OrdinalIgnoreCase)).Select(dr => dr).ToArray();
            if (rowsToDelete.Length > 0)
            {
                foreach (var row in rowsToDelete)
                {
                    row.Delete();
                }
                _accessCodeTable.AcceptChanges();
            }
            rowsToDelete = _allAccessCode.Tables[0].AsEnumerable().Where(dr => dr.Field<string>("AccessCode").StartsWith(breakPrefix, StringComparison.OrdinalIgnoreCase)).Select(dr => dr).ToArray();
            if (rowsToDelete.Length > 0)
            {
                foreach (var row in rowsToDelete)
                {
                    row.Delete();
                }
                _allAccessCode.AcceptChanges();
            }
        }

        /// <summary>
        /// Processes the without underscore access code.
        /// </summary>
        /// <param name="result">The result.</param>
        private void ProcessWithoutUnderscoreAccessCode(IEnumerable<IGrouping<int, DataRow>> result)
        {
            var withoutUnderscore = result.SingleOrDefault(g => g.Key == 0);
            if (withoutUnderscore != null)
            {
                foreach (var dataRow in withoutUnderscore)
                {
                    var accessCode = dataRow.Field<string>("AccessCode");
                    _queryValues.Add(new FieldValue(accessCode.Trim()));
                    var rowsToDelete = _accessCodeTable.AsEnumerable().Where(dr => string.Equals(dr.Field<string>("AccessCode"), accessCode, StringComparison.Ordinal)).Select(dr => dr).ToArray();
                    foreach (var row in rowsToDelete)
                    {
                        row.Delete();
                    }
                    _accessCodeTable.AcceptChanges();
                }
            }
        }

        /// <summary>
        /// Gets the break.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <param name="value">The value.</param>
        /// <param name="count">The count.</param>
        /// <returns>
        /// Returns prefix
        /// </returns>
        private static string GetBreak(string accessCode, string value, int count)
        {
            var match = Regex.Match(accessCode, "((" + value + ").*?){" + count.ToString(CultureInfo.InvariantCulture) + "}", RegexOptions.None, TimeSpan.FromSeconds(60));
            var matchIndex = -1;
            if (match.Success)
            {
                matchIndex = match.Groups[2].Captures[count - 1].Index;
            }
            return matchIndex != -1 ? accessCode.Substring(0, matchIndex + 1) : accessCode;
        }

        /// <summary>
        /// Gets the table.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable GetTable()
        {
            var table = new DataTable {Locale = CultureInfo.InvariantCulture};
            table.Columns.Add("AccessCode", typeof (string));
            return table;
        }

        #endregion
    }
}
