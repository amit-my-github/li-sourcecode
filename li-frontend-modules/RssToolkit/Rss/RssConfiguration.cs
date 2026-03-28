using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RssToolkit.Rss
{
    /// <summary>
    /// RSS configuration class
    /// </summary>
    public static class RssConfiguration
    {

        /// <summary>
        /// The temporary directory base path
        /// </summary>
        public static string TempDirectoryBasePath = string.Empty;
        
        /// <summary>
        /// The request timeout
        /// </summary>
        public static int RequestTimeout = 10000;
    }
}
