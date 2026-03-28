using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Department and function area list provider test class.
    /// </summary>
    public static class DepartmentAndFunctionAreaListProviderTestData
    {
       
        /// <summary>
        /// Gets the department response data.
        /// </summary>
        /// <value>
        /// The department response data.
        /// </value>
        public static SolrResult DepartmentResponseData
        {
            get
            {
                return new SolrResult
                {
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    "Department", new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("NINTec", 52),
                                            new KeyValuePair<string, int>("ITew", 83),
                                            new KeyValuePair<string, int>("Accounts",20)
                                        }
                                }
                            }
                };
            }
        }

        /// <summary>
        /// Gets the department null response data.
        /// </summary>
        /// <value>
        /// The department null response data.
        /// </value>
        public static SolrResult DepartmentNullResponseData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the department response data.
        /// </summary>
        /// <value>
        /// The department response data.
        /// </value>
        public static SolrResult FunctionResponseData
        {
            get
            {
                return new SolrResult
                {
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    "FunctionArea", new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("Coding", 5),
                                            new KeyValuePair<string, int>("Developer", 8),
                                            new KeyValuePair<string, int>("Software Engg",2)
                                        }
                                }
                            }
                };
            }
        }
    }
}
