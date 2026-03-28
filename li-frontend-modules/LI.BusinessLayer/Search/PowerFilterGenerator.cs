using LI.BusinessLayer.Search.Query;
using LI.Core.Common.Constants;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Power filter generator class
    /// </summary>
    public class PowerFilterGenerator : BusinessBase, IPowerFilterGenerator
    {
        #region Member variables

        /// <summary>
        /// The group texts
        /// </summary>
        private readonly Dictionary<string, string> _groupTexts = new Dictionary<string, string>
        {
            {"DD_YEAR", PowerFilterGroup.Date},
            {"DD_MONTH", PowerFilterGroup.Date},
            {"DD_DATE", PowerFilterGroup.Date},
            {"PublicationDate", PowerFilterGroup.Date},
            {"EnactmentDate", PowerFilterGroup.Date},
            {"DatePublication", PowerFilterGroup.Date},
            {"DateEnactment", PowerFilterGroup.Date},
            {"IssuingInstitution", PowerFilterGroup.IssuingInstitution},
            {"Instantie", PowerFilterGroup.IssuingInstitution},
            {"Source", PowerFilterGroup.Source},
            {"Sources", PowerFilterGroup.Source},
            {"DocumentSubType", PowerFilterGroup.DocumentSubtype},
            {"DocumentSubSubType", PowerFilterGroup.DocumentType},
            {"DocumentType", PowerFilterGroup.DocumentType},
            {"PARL_DOSSIER", PowerFilterGroup.ParliamentDossierNumber},
            {"term", PowerFilterGroup.Term}
        };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PowerFilterGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public PowerFilterGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
            AppliedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the applied filters.
        /// </summary>
        /// <value>
        /// The applied filters.
        /// </value>
        public ICollection<string> AppliedFilters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns power filters
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "FxCop is unable to detect c# 6 syntax")]
        public ICollection<Model.BusinessModel.Search.PowerFilter> Generate(SolrResult result)
        {
            List<Model.BusinessModel.Search.PowerFilter> powerFilters = null;
            if (result?.ExtendedResult?.PowerFilters != null && result.ExtendedResult.PowerFilters.Count > 0)
            {
                powerFilters = new List<Model.BusinessModel.Search.PowerFilter>();
                foreach (var powerFilter in result.ExtendedResult.PowerFilters)
                {
                    if ((AppliedFilters != null && AppliedFilters.Contains(powerFilter.Filter)) || result.FacetQueries == null || !result.FacetQueries.ContainsKey(powerFilter.Filter) || result.FacetQueries[powerFilter.Filter] == 0 || result.FacetQueries[powerFilter.Filter] == result.NumberFound) continue;
                    var text = QueryTermUtility.CleanupTerm(powerFilter.Value);
                    powerFilters.Add(new Model.BusinessModel.Search.PowerFilter
                    {
                        Filter = SolrQueryComment.PrependComment(powerFilter.Filter, text),
                        DisplayText = text,
                        GroupText = GetGroupText(powerFilter.Id),
                        Count = result.FacetQueries[powerFilter.Filter]
                    });
                }
            }
            return powerFilters?.OrderBy(p => p.DisplayText).ToList();
        }

        /// <summary>
        /// Gets the group text.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <returns>
        /// Returns group text
        /// </returns>
        private string GetGroupText(string field)
        {
            var data = field.Split(new[] {'/'}, StringSplitOptions.RemoveEmptyEntries);
            return _groupTexts.ContainsKey(data[0]) ? _groupTexts[data[0]] : data[0];
        }

        #endregion
    }
}
