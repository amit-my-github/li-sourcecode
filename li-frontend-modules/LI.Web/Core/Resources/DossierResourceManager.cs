using LI.Core.Common.Constants;
using System;
using System.Globalization;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Dossier resource manager class
    /// </summary>
    public static class DossierResourceManager
    {
        #region Methods

        /// <summary>
        /// Gets the dossier collection display text.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns dossier collection display text as per dossier type
        /// </returns>
        public static string GetDossierCollectionDisplayText(string dossierType)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.Collection : TextResources.Dossier;
        }

        /// <summary>
        /// Gets the dossier collection not exists text.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns dossier collection not exists text as per dossier type
        /// </returns>
        public static string GetDossierCollectionNotExistsText(string dossierType)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierNoCollectionExist : TextResources.SaveDocumentInDossierNoDossierExist;
        }

        /// <summary>
        /// Gets the maximum dossier main display text.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns display text for maximum document in use for given dossier type. 
        /// </returns>
        public static string GetMaxDossierMainDisplayText(string dossierType)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierMaxCollectionMain : TextResources.SaveDocumentInDossierMaxDossierMain;
        }

        /// <summary>
        /// Saves the document in dossier duplicate dossier document main.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>
        /// Returns dossier/collection already exists text as per dossier type.
        /// </returns>
        public static string SaveDocumentInDossierDuplicateDossierDocMain(string dossierType, string dossierName)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierDuplicateCollectionDocMain : string.Format(CultureInfo.InvariantCulture, TextResources.SaveDocumentInDossierDuplicateDossierDocMain, dossierName);
        }

        /// <summary>
        /// Gets the dossier collection display text for existing file.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns dossier/collection display text as per dossier type.
        /// </returns>
        public static string GetDossierCollectionDisplayTextForExistingFile(string dossierType)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierLinkExistingCollection : TextResources.SaveDocumentInDossierLinkExistingDossier;
        }

        /// <summary>
        /// Gets the dossier collection display text for new file.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns dossier/collection display text as per dossier type.
        /// </returns>
        public static string GetDossierCollectionDisplayTextForNewFile(string dossierType)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierLinkNewCollection : TextResources.NewDossier;
        }

        /// <summary>
        /// Gets the dossier collection displaytext for duplicate document allowed.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>
        /// Returns dossier/collection display text for duplicate document allowed.
        /// </returns>
        public static string GetDossierCollectionDisplayTextForDuplicateDocumentAllowed(string dossierType, string dossierName)
        {
            return string.Format(CultureInfo.InvariantCulture, TextResources.SaveDocumentInFileDossierSaveWithDuplicatesMain, string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) ? TextResources.SourceText : TextResources.DocumentText, dossierName);
        }

        /// <summary>
        /// Gets the dossier collection display text for success.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>
        /// Returns dossier/collection display text for success.
        /// </returns>
        public static string GetDossierCollectionDisplayTextForSuccess(string dossierType, string dossierName)
        {
            return string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase)
                ? string.Format(CultureInfo.InvariantCulture, TextResources.SaveDocumentInFileDocumentAddedTo, dossierName)
                : string.Format(CultureInfo.InvariantCulture, TextResources.SaveDocumentInFileDocumentAddedToDossier, dossierName);
        }

        #endregion  
    }
}