using System.Collections.Generic;

namespace LI.WebApi.Test.TestData
{
    /// <summary>
    /// Sub site information class
    /// </summary>
    public static class SubSiteInformation
    {
        #region Properties

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> SubSites
        {
            get
            {
                var subSites = new List<Model.BusinessModel.SubSite.SubSiteInformation>
                {
                    new Model.BusinessModel.SubSite.SubSiteInformation
                    {
                        Code = "LI",
                        DefaultTheme = "Red",
                        Id = 1,
                        IsDefault = true,
                        Name = "Legal Intelligence"
                    },
                    new Model.BusinessModel.SubSite.SubSiteInformation
                    {
                        Code = "TI",
                        DefaultTheme = "TaxIntelligence",
                        Id = 2,
                        IsDefault = false,
                        Name = "Tax Intelligence"
                    },
                    new Model.BusinessModel.SubSite.SubSiteInformation
                    {
                        Code = "PI",
                        DefaultTheme = "PublicIntelligence",
                        Id = 3,
                        IsDefault = false,
                        Name = "Public Intelligence"
                    }
                };
                return subSites;
            }
        }

        #endregion
    }
}
