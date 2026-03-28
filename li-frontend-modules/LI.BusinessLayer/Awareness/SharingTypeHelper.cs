using LI.Core.Common.Constants;
using LI.Resources.Localization;
using System;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Sharing type helper class
    /// </summary>
    public static class SharingTypeHelper
    {
        #region Methods

        /// <summary>
        /// Gets the name of the sharing type.
        /// </summary>
        /// <param name="typeId">The type identifier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns sharing type according to type identifier.
        /// </returns>
        public static string GetSharingTypeName(int typeId, string uiCultureCode)
        {
            var sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
            switch (typeId)
            {
                case SharingTypes.Private:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
                    break;
                case SharingTypes.Company:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.Company, uiCultureCode);
                    break;
                case SharingTypes.Group:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.Group, uiCultureCode);
                    break;
                case SharingTypes.Public:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePublic, uiCultureCode);
                    break;
            }
            return sharingType;
        }

        /// <summary>
        /// Gets the shared by text.
        /// </summary>
        /// <param name="sharedBy">The shared by.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the shared by text.
        /// </returns>
        public static string GetSharedByText(string sharedBy, string uiCultureCode)
        {
            var sharedByText = sharedBy;
            if (string.Equals(sharedBy, SharingTypeName.PublicShared, StringComparison.OrdinalIgnoreCase))
            {
                sharedByText = TextResourceManager.GetResource(TextResourceKeys.PublicShared, uiCultureCode);
            }
            else if (string.Equals(sharedBy, SharingTypeName.NotShared, StringComparison.OrdinalIgnoreCase))
            {
                sharedByText = TextResourceManager.GetResource(TextResourceKeys.NotShared, uiCultureCode);
            }
            else if (string.Equals(sharedBy, SharingTypeName.SharedByMe, StringComparison.OrdinalIgnoreCase))
            {
                sharedByText = TextResourceManager.GetResource(TextResourceKeys.SharedByMe, uiCultureCode);
            }
            else if (string.Equals(sharedBy, SharingTypeName.SharedWithMe, StringComparison.OrdinalIgnoreCase))
            {
                sharedByText = TextResourceManager.GetResource(TextResourceKeys.SharedWithMe, uiCultureCode);
            }
            return sharedByText;
        }

        /// <summary>
        /// Gets the sharing type.
        /// </summary>
        /// <param name="typeId">The type identifier.</param>
        /// <returns>Return the sharing type.</returns>
        public static string GetSharingType(int typeId)
        {
            var sharingType = SharingTypeName.Private;
            if (typeId == SharingTypes.Private)
            {
                sharingType = SharingTypeName.Private;
            }
            else if (typeId == SharingTypes.Company)
            {
                sharingType = SharingTypeName.Company;
            }
            else if (typeId == SharingTypes.Group)
            {
                sharingType = SharingTypeName.Group;
            }
            else if (typeId == SharingTypes.Public)
            {
                sharingType = SharingTypeName.Public;
            }
            return sharingType;
        }
        
        #endregion
    }
}
