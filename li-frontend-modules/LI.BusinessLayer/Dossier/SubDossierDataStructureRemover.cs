using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Sub dossier data structure remover class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISubDossierDataStructureRemover" />
    public class SubDossierDataStructureRemover : BusinessBase, ISubDossierDataStructureRemover
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierDataStructureRemover"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SubDossierDataStructureRemover(string subSiteCode)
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
        /// <returns>
        /// Returns the sub dossier data structure.
        /// </returns>
        public ICollection<DossierData> PrepareSubDossierDataStructure(DeleteSubDossierRequest requestData, ICollection<DossierData> dossierData)
        {
            var dossierDetails = new List<DossierData>();
            if (requestData != null && dossierData != null && dossierData.Count > 0)
            {
                var sortIndex = 1;
                var isNodeAdd = true;
                var deleteNodeLevel = 0;
                foreach (var item in dossierData)
                {
                    if (item.Level == 0)
                    {
                        if (isNodeAdd)//Update normal documents
                        {
                            AddDossierDocument(item, sortIndex, dossierDetails, SubDossierOperation.Update);
                            sortIndex += 1;
                        }
                        else //Mark as delete normal documents
                        {
                            AddDossierDocument(item, sortIndex, dossierDetails, SubDossierOperation.Delete);
                        }
                    }
                    else
                    {
                        if (requestData.DossierDocumentId == item.DossierDocumentId)//Mark as delete selected header.
                        {
                            deleteNodeLevel = item.Level;
                            AddDossierDocument(item, sortIndex, dossierDetails, SubDossierOperation.Delete);
                            isNodeAdd = false;
                        }
                        else
                        {
                            if (!isNodeAdd && item.Level > deleteNodeLevel)//Mark as delete header(s) which is under the deleted header.
                            {
                                AddDossierDocument(item, sortIndex, dossierDetails, SubDossierOperation.Delete);
                            }
                            else//update existence header level.
                            {
                                AddDossierDocument(item, sortIndex, dossierDetails, SubDossierOperation.Update);
                                sortIndex += 1;
                                isNodeAdd = true;
                            }
                        }
                    }
                }
            }
            return dossierDetails;
        }

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="dossierDetails">The dossier details.</param>
        /// <param name="subDossierOperation">The sub dossier operation.</param>
        private static void AddDossierDocument(DossierData dossierData, int sortIndex, ICollection<DossierData> dossierDetails, string subDossierOperation)
        {
            var dossierDetail = new DossierData
            {
                DossierDocumentId = dossierData.DossierDocumentId,
                SortingPriority = sortIndex,
                HeaderName = string.Equals(dossierData.DocumentType, DossierDocumentType.Header, StringComparison.OrdinalIgnoreCase) ? dossierData.HeaderName : string.Empty,
                Level = dossierData.Level,
                DossierItemId = dossierData.DossierItemId,
                DocumentType = dossierData.DocumentType,
                Operation = subDossierOperation
            };
            dossierDetails.Add(dossierDetail);
        }

        #endregion

    }
}
