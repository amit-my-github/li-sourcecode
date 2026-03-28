using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.TestConfiguration.Configuration
{
    /// <summary>
    /// Search configuration class
    /// </summary>
    public static class SearchConfiguration
    {
        #region Methods

        /// <summary>
        /// Gets the mock.
        /// </summary>
        /// <returns>Returns mock</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Mock<ISearchParameterProvider> GetMock()
        {
            var mockSearchParameterProvider = new Mock<ISearchParameterProvider>();
            SetDefaultSetting(mockSearchParameterProvider);
            SearchConfigurationManager.SetProvider(mockSearchParameterProvider.Object);
            return mockSearchParameterProvider;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockSearchParameterProvider">The mock search parameter provider.</param>
        private static void SetDefaultSetting(Mock<ISearchParameterProvider> mockSearchParameterProvider)
        {
            //Parameters
            mockSearchParameterProvider.Setup(x => x.GetKey(SearchParameter.FixedSolrQueryParameters, It.IsAny<string>(), It.IsAny<string>())).Returns("q.op=AND&defType=lilu&df=Text_Text_2");
            mockSearchParameterProvider.Setup(x => x.GetKey(SearchParameter.SolrCloudSpellcheckUrl, It.IsAny<string>(), It.IsAny<string>())).Returns(@"https://solr.test.legalintelligence.com/solr/Legal/");
            mockSearchParameterProvider.Setup(x => x.GetKey(SearchParameter.SpellcheckMaxWordFrequency, It.IsAny<string>(), It.IsAny<int>())).Returns(5);
            mockSearchParameterProvider.Setup(x => x.GetKey(SearchParameter.SpellcheckMinAlternateFrequency, It.IsAny<string>(), It.IsAny<int>())).Returns(100);
            mockSearchParameterProvider.Setup(x => x.GetKey(SearchParameter.TopResultBoost, It.IsAny<string>(), It.IsAny<string>())).Returns("1000.0");

            //QueryConstructor
            var queryConstructor = new QueryConstructor {Query = "_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\""};
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery", "*:*"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryFields", "Text_Text_2 Title_Text_2^1.2 Summary_Text_2^1.1"));
            queryConstructor.HighlightParameters.Add(new KeyValuePair<string, string>("hl.q", "_query_:\"{!lithes v=$userQuery qf=$queryFields}\""));
            queryConstructor.HighlightParameters.Add(new KeyValuePair<string, string>("hl.fl", "Text_Text_2,Title_Text_2"));
            queryConstructor.SpellcheckParameters.Add(new KeyValuePair<string, string>("spellcheck.count", "20"));
            queryConstructor.SpellcheckParameters.Add(new KeyValuePair<string, string>("spellcheck.extendedResults", "true"));
            queryConstructor.SpellcheckParameters.Add(new KeyValuePair<string, string>("spellcheck.dictionary", "notnormalised"));
            mockSearchParameterProvider.Setup(x => x.GetQueryConstructor(It.IsAny<ApplicationParameter>(), It.IsAny<string>())).Returns(queryConstructor);

        }

        #endregion
    }
}
