using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Bank provider service proxy class
    /// </summary>
    public class BankProviderServiceProxy : ServiceProxyBase, IBankProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BankProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BankProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/BankProvider/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the banks.
        /// </returns>
        public ICollection<Bank> GetBanks(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<List<Bank>>("GetBanks", queryParam);
        }

        #endregion
    }
}