using LI.Core.Common.Constants;
using System.Globalization;

namespace LI.BusinessLayer.Dossier
{
	/// <summary>
	/// Dossier permalink class
	/// </summary>
	public class DossierPermalink : BusinessBase, IDossierPermalink
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DossierPermalink"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public DossierPermalink(string subSiteCode)
		{
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the dossier permalink.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns dossier permalink
		/// </returns>
		public string GetDossierPermalink(long dossierId)
		{
			return string.Format(CultureInfo.InvariantCulture, Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/dossiers/{0}", dossierId);
		}

		/// <summary>
		/// Gets the dossier note permalink.
		/// </summary>
		/// <param name="uuid">The UUID.</param>
		/// <returns>
		/// Returns dossier note permalink
		/// </returns>
		public string GetDossierNotePermalink(string uuid)
		{
			return string.Format(CultureInfo.InvariantCulture, Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/permalink?dnid={0}", uuid);
		}

		/// <summary>
		/// Gets the sub dossier permalink.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="subDossierId">The sub dossier identifier.</param>
		/// <returns>
		/// Returns sub dossier permalink
		/// </returns>
		public string GetSubDossierPermalink(long dossierId, long subDossierId)
		{
			return string.Format(CultureInfo.InvariantCulture, "dossiers/{0}?subdossierid={1}", dossierId, subDossierId);
		}

		/// <summary>
		/// Gets the document permalink.
		/// </summary>
		/// <param name="documentUrl">The document URL.</param>
		/// <returns>
		/// Returns document permalink
		/// </returns>
		public string GetDocumentPermalink(string documentUrl)
		{
			return Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/" + documentUrl;
		}

		/// <summary>
		/// Gets the citation permalink.
		/// </summary>
		/// <param name="citationId">The citation identifier.</param>
		/// <returns>
		/// Returns citation permalink.
		/// </returns>
		public string GetCitationPermalink(string citationId)
		{
			return string.Format(CultureInfo.InvariantCulture, Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/dossiers?citationid={0}", citationId);
		}

		#endregion
	}
}