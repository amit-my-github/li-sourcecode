using System;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
  /// <summary>
  /// Interface for the PDF header.
  /// </summary>
  [CLSCompliant(false)]
    public interface IPdfHeaderFooter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns dossier name</returns>
        string GetDossierName(DossierData dossier);

        /// <summary>
        /// Gets the dossier short date.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns dossier short date</returns>
        string GetDossierShortDate(DossierData dossier);

        /// <summary>
        /// Gets the encoded header logo.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the path of the logo
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Itext")]
        string GetEncodedHeaderLogo(int userId);

        #endregion

    }
}