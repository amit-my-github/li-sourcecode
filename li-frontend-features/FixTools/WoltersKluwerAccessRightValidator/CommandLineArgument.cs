using System.Collections.Generic;

namespace WoltersKluwerAccessRightValidator
{
    /// <summary>
    /// Command line argument class
    /// </summary>
    public static class CommandLineArgument
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds  { get; private set; } = new List<int>();
        
        #endregion
    }
}
