using LI.BusinessLayer.Configuration;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
  /// <summary>
  /// PDF header footer class
  /// </summary>
  public class PdfHeaderFooter : BusinessBase, IPdfHeaderFooter
    {

        #region Member variables

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfHeaderFooter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="companyRepository">The company repository.</param>
        public PdfHeaderFooter(string subSiteCode, IDossierPermalink dossierPermalink, ICompanyRepository companyRepository)
        {
            _dossierPermalink = dossierPermalink;
            _companyRepository = companyRepository;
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
            _dossierPermalink.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierPermalink.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns dossier name</returns>
        public string GetDossierName(DossierData dossier)
        {
            var dossierName = string.Empty;
            if (dossier != null)
            {
                dossierName = dossier.DossierInformation.Name;
                if (!string.IsNullOrWhiteSpace(dossier.DossierInformation.Name) && dossier.DossierInformation.Name.Length > ConfigurationParameter.MaxDossierNameTextLengthForPdf)
                {
                    dossierName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", dossier.DossierInformation.Name.Substring(0, ConfigurationParameter.MaxDossierNameTextLengthForPdf).Trim(), "...");
                }
            }
            return dossierName;
        }

        /// <summary>
        /// Gets the encoded header logo.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the path of the logo
        /// </returns>
        public string GetEncodedHeaderLogo(int userId)
        {
            var logoPath = string.Empty;
            if (userId > 0)
            {
                var companyData = _companyRepository.GetCompanyLogoByUserId(userId, SubSiteCode);
                logoPath = companyData?.LogoImage != null
                    ? "data:" + companyData.LogoImageContentType + ";base64," + Convert.ToBase64String(companyData.LogoImage, 0, companyData.LogoImage.Length)
                    : AppDomain.CurrentDomain.BaseDirectory + @"Images\logo_" + SubSiteCode + ".gif";
            }
            return logoPath;
        }

        /// <summary>
        /// Gets the dossier short date.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns dossier short date</returns>
        public string GetDossierShortDate(DossierData dossier)
        {
            return dossier != null ? CultureHelper.GetShortDate(UiCultureCode, dossier.CurrentDate) : string.Empty;
        }

        #endregion
    }
}