using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Sub dossier data structure provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISubDossierDataStructureProvider" />
    public class SubDossierDataStructureProvider : BusinessBase, ISubDossierDataStructureProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierDataStructureProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SubDossierDataStructureProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepares the sub dossier data structure.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <returns>
        /// Returns the sub dossier data structure.
        /// </returns>
        public ICollection<DossierData> PrepareSubDossierDataStructure(CreateSubDossierRequest requestData, ICollection<DossierData> dossierData, string headerName)
        {
            var dossierDetails = new List<DossierData>();
            if (requestData != null)
            {
                var sortIndex = 1;
                var nodeAddedOnTopLevel = false;
                if (dossierData != null && dossierData.Count > 0)
                {
                    var newLevel = 1;
                    const int maxLevel = ConfigurationParameter.SubDossierMaxLevel;
                    var plugNewNode = false;
                    foreach (var item in dossierData)
                    {
                        if (item.Level == 0)
                        {
                            //Update normal document.
                            sortIndex = AddUpdateDossierDocument(false, item, sortIndex, dossierDetails, item.Level, string.Empty);
                        }
                        else
                        {
                            var currentLevel = item.Level;
                            if (requestData.ParentDossierDocumentId == 0 && !nodeAddedOnTopLevel)
                            {
                                //Insert level 1 header before existing header.
                                AddUpdateDossierDocument(true, item, sortIndex, dossierDetails, 1, headerName);
                                sortIndex += 1;
                                nodeAddedOnTopLevel = true;
                                sortIndex = AddUpdateDossierDocument(false, item, sortIndex, dossierDetails, currentLevel, item.HeaderName);
                            }
                            else if (requestData.ParentDossierDocumentId != 0 && requestData.ParentDossierDocumentId == item.DossierDocumentId)
                            {
                                //Insert level < 1 header after parent.
                                sortIndex = AddUpdateDossierDocument(false, item, sortIndex, dossierDetails, currentLevel, item.HeaderName);
                                newLevel = currentLevel + 1;
                                if (newLevel > maxLevel)
                                {
                                    newLevel = maxLevel;
                                }

                                plugNewNode = true;
                            }
                            else
                            {
                                if (plugNewNode)
                                {
                                    AddUpdateDossierDocument(true, item, sortIndex, dossierDetails, newLevel, headerName);
                                    sortIndex += 1;
                                    plugNewNode = false;
                                    nodeAddedOnTopLevel = true;
                                }

                                //Update existing header.
                                sortIndex = AddUpdateDossierDocument(false, item, sortIndex, dossierDetails, currentLevel, item.HeaderName);
                            }
                        }
                    }

                    if (requestData.ParentDossierDocumentId == 0 && !nodeAddedOnTopLevel)
                    {
                        //if level 1 header not inserted above loop then add here.
                        AddUpdateDossierDocument(true, null, sortIndex, dossierDetails, 1, headerName);
                    }
                    else if (plugNewNode)
                    {
                        AddUpdateDossierDocument(true, null, sortIndex, dossierDetails, newLevel, headerName);
                    }
                }
                else
                {
                    //Add header if dossier is blank.
                    AddUpdateDossierDocument(true, null, sortIndex, dossierDetails, 1, headerName);
                }
            }

            return dossierDetails;
        }

        /// <summary>
        /// Add/update dossier document.
        /// </summary>
        /// <param name="isAdd">if set to <c>true</c> for add operation.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="dossierDetails">The dossier details.</param>
        /// <param name="level">The level.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <returns>
        /// Returns sorting priority.
        /// </returns>
        private static int AddUpdateDossierDocument(bool isAdd, DossierData dossierData, int sortIndex, ICollection<DossierData> dossierDetails, int level, string headerName)
        {
            var dossierDetail = new DossierData
            {
                DossierDocumentId = isAdd ? 0 : dossierData.DossierDocumentId,
                SortingPriority = sortIndex,
                HeaderName = headerName,
                Level = level,
                DossierItemId = isAdd ? string.Empty : dossierData.DossierItemId,
                DocumentType = isAdd ? string.Empty : dossierData.DocumentType,
                Operation = isAdd ? SubDossierOperation.Create : SubDossierOperation.Update
            };
            dossierDetails.Add(dossierDetail);
            sortIndex = isAdd ? sortIndex : sortIndex + 1;
            return sortIndex;
        }

        #endregion
    }
}
