using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Dossier note status updater service proxy class.
    /// </summary>
    public class DossierNoteStatusUpdaterServiceProxy : ServiceProxyBase, IDossierNoteStatusUpdaterServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteStatusUpdaterServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DossierNoteStatusUpdaterServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Dossier/DossierNoteStatusUpdater/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates status of pending notes of the given specified user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Update(long dossierId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)}
            };
            GetRequest<object>("Update", queryParam);
        }

        #endregion
    }
}
