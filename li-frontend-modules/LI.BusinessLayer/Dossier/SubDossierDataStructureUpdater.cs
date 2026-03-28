using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Sub dossier data structure updater class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISubDossierDataStructureUpdater" />
    public class SubDossierDataStructureUpdater : BusinessBase, ISubDossierDataStructureUpdater
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierDataStructureUpdater"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SubDossierDataStructureUpdater(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepares the move sub dossier data structure.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns structured dossier documents.
        /// </returns>
        public ICollection<DossierData> PrepareSubDossierDataStructure(MoveSubDossierRequest requestData, ICollection<DossierData> dossierData)
        {
            var structuredDossierDocuments = new List<DossierData>();
            if (requestData != null && dossierData.HasItem())
            {
                var moveSubDossierDocuments = GetMoveSubDossierDocuments(requestData, dossierData);
                var sortIndex = 1;
                if (moveSubDossierDocuments.HasItem())
                {
                    var isAppendComplete = false;
                    var dossierDocumentIds = moveSubDossierDocuments.Select(x => x.DossierDocumentId).ToList();
                    var dossierDocuments = dossierData.Where(x => !dossierDocumentIds.Contains(x.DossierDocumentId)).OrderBy(x => x.SortingPriority).ToList();
                    if (dossierDocuments.HasItem())
                    {
                        var isAppendDetection = false;
                        var parentLevel = 1;
                        foreach (var dossierDocument in dossierDocuments)
                        {
                            if (dossierDocument.Level == 0) //for notes and documents
                            {
                                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.General);
                                sortIndex += 1;
                            }
                            else //for sub-dossier
                            {
                                if (requestData.ParentDossierDocumentId == 0) //move at root level
                                {
                                    MoveAtRootLevel(requestData, ref isAppendComplete, structuredDossierDocuments, moveSubDossierDocuments, dossierDocument, ref sortIndex, ref isAppendDetection, ref parentLevel);
                                }
                                else if (requestData.ParentDossierDocumentId != 0 && requestData.ParentDossierDocumentId == requestData.ReferenceId) //Move between tow different level except root level top
                                {
                                    MoveBetweenTwoDifferentLevelExceptRootLevelTop(requestData, dossierDocument, structuredDossierDocuments, ref sortIndex, moveSubDossierDocuments, ref isAppendDetection, ref parentLevel, ref isAppendComplete);
                                }
                                else if (requestData.ParentDossierDocumentId != 0 && requestData.ParentDossierDocumentId != requestData.ReferenceId) //move at same level except level root level
                                {
                                    MoveAtSameLevelExceptRootLevel(requestData, ref isAppendComplete, dossierDocument, structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex, ref isAppendDetection, ref parentLevel);
                                }
                            }
                        }
                    }

                    if (!isAppendComplete)
                    {
                        AppendDocuments(structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex);
                    }
                }
            }
            return structuredDossierDocuments;
        }


        /// <summary>
        /// Moves at same level except root level.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="isAppendComplete">if set to <c>true</c> when append complete.</param>
        /// <param name="dossierDocument">The dossier document.</param>
        /// <param name="structuredDossierDocuments">The structured dossier documents.</param>
        /// <param name="moveSubDossierDocuments">The move sub dossier documents.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="isAppendDetection">if set to <c>true</c> when append detection.</param>
        /// <param name="parentLevel">The parent level.</param>
        private static void MoveAtSameLevelExceptRootLevel(MoveSubDossierRequest requestData, ref bool isAppendComplete, DossierData dossierDocument, ICollection<DossierData> structuredDossierDocuments, ICollection<DossierData> moveSubDossierDocuments, ref int sortIndex, ref bool isAppendDetection, ref int parentLevel)
        {
            if (requestData.IsReorderSubDossier && requestData.ReferenceId == 0 && !isAppendComplete && requestData.ParentDossierDocumentId == dossierDocument.DossierDocumentId)// move at top level 
            {
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
                if (string.Equals(requestData.Position, MoveSubDossierPosition.First, StringComparison.OrdinalIgnoreCase))
                {
                    isAppendDetection = true;
                    parentLevel = dossierDocument.Level + 1;
                }
            }
            else if (requestData.ReferenceId == dossierDocument.DossierDocumentId)//at bottom or after one of sub-dossier
            {
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
                if (string.Equals(requestData.Position, MoveSubDossierPosition.After, StringComparison.OrdinalIgnoreCase))
                {
                    isAppendDetection = true;
                    parentLevel = dossierDocument.Level;
                }
            }
            else
            {
                if (isAppendDetection && parentLevel >= dossierDocument.Level)
                {
                    if (!isAppendComplete)
                    {
                        AppendDocuments(structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex);
                        isAppendComplete = true;
                    }
                    isAppendDetection = false;
                }
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
            }
        }

        /// <summary>
        /// Moves the between two different level except root level top.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierDocument">The dossier document.</param>
        /// <param name="structuredDossierDocuments">The structured dossier documents.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="moveSubDossierDocuments">The move sub dossier documents.</param>
        /// <param name="isAppendDetection">if set to <c>true</c> when append detection.</param>
        /// <param name="parentLevel">The parent level.</param>
        /// <param name="isAppendComplete">if set to <c>true</c> when append complete.</param>
        private static void MoveBetweenTwoDifferentLevelExceptRootLevelTop(MoveSubDossierRequest requestData, DossierData dossierDocument, ICollection<DossierData> structuredDossierDocuments, ref int sortIndex, ICollection<DossierData> moveSubDossierDocuments, ref bool isAppendDetection, ref int parentLevel, ref bool isAppendComplete)
        {
            if (requestData.ParentDossierDocumentId == dossierDocument.DossierDocumentId)//move other level except root level at last position
            {
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
                if (string.Equals(requestData.Position, MoveSubDossierPosition.Last, StringComparison.OrdinalIgnoreCase))
                {
                    isAppendDetection = true;
                    parentLevel = dossierDocument.Level;
                }
            }
            else
            {
                if (isAppendDetection && parentLevel >= dossierDocument.Level)
                {
                    if (!isAppendComplete)
                    {
                        AppendDocuments(structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex);
                        isAppendComplete = true;
                    }
                    isAppendDetection = false;
                }
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
            }
        }

        /// <summary>
        /// Moves at root level.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="isAppendComplete">if set to <c>true</c> when append complete.</param>
        /// <param name="structuredDossierDocuments">The structured dossier documents.</param>
        /// <param name="moveSubDossierDocuments">The move sub dossier documents.</param>
        /// <param name="dossierDocument">The dossier document.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="isAppendDetection">if set to <c>true</c> when append detection.</param>
        /// <param name="parentLevel">The parent level.</param>
        private static void MoveAtRootLevel(MoveSubDossierRequest requestData, ref bool isAppendComplete, ICollection<DossierData> structuredDossierDocuments, ICollection<DossierData> moveSubDossierDocuments, DossierData dossierDocument, ref int sortIndex, ref bool isAppendDetection, ref int parentLevel)
        {
            if (requestData.IsReorderSubDossier && requestData.ReferenceId == 0 && !isAppendComplete) //Move at top level 
            {
                if (string.Equals(requestData.Position, MoveSubDossierPosition.Before, StringComparison.OrdinalIgnoreCase) || string.Equals(requestData.Position, MoveSubDossierPosition.First, StringComparison.OrdinalIgnoreCase))
                {
                    AppendDocuments(structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex);
                    isAppendComplete = true;
                }
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
            }
            else if (requestData.ReferenceId == dossierDocument.DossierDocumentId) //Move bottom or after one of sub-dossier
            {
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
                if (string.Equals(requestData.Position, MoveSubDossierPosition.After, StringComparison.OrdinalIgnoreCase))
                {
                    isAppendDetection = true;
                    parentLevel = dossierDocument.Level;
                }
            }
            else
            {
                if (isAppendDetection && parentLevel >= dossierDocument.Level)
                {
                    if (!isAppendComplete)
                    {
                        AppendDocuments(structuredDossierDocuments, moveSubDossierDocuments, ref sortIndex);
                        isAppendComplete = true;
                    }
                    isAppendDetection = false;
                }
                AddStructuredDocuments(dossierDocument, structuredDossierDocuments, sortIndex, DossierDocumentType.Header);
                sortIndex += 1;
            }
        }

        /// <summary>
        /// Gets the move sub dossier documents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns the move sub dossier documents.
        /// </returns>
        private static ICollection<DossierData> GetMoveSubDossierDocuments(MoveSubDossierRequest requestData, ICollection<DossierData> dossierData)
        {
            var nodeLevel = 1;
            var moveDossierDetails = new List<DossierData>();
            if (dossierData.HasItem())
            {
                if (requestData.ParentDossierDocumentId != 0)
                {
                    var dossierDetail = dossierData.FirstOrDefault(x => x.DossierDocumentId == requestData.ParentDossierDocumentId);
                    if (dossierDetail != null)
                    {
                        nodeLevel = dossierDetail.Level + 1;
                    }
                }
                var isMove = false;
                var moveNodeLevel = 0;
                foreach (var item in dossierData)
                {
                    var dossierDocumentId = item.DossierDocumentId;
                    var level = item.Level;
                    if (requestData.DossierDocumentId == dossierDocumentId)//add selected sub-dossier which want to move
                    {
                        isMove = true;
                        moveNodeLevel = level;
                        AddMoveDossierDocuments(item, moveDossierDetails, nodeLevel, DossierDocumentType.Header);
                    }
                    else
                    {
                        if (isMove)
                        {
                            if (level == 0)//add note/document inside selected sub-dossier
                            {
                                AddMoveDossierDocuments(item, moveDossierDetails, level, DossierDocumentType.General);
                            }
                            else
                            {
                                if (level > moveNodeLevel)//add sub-dossier inside selected sub-dossier
                                {
                                    var newLevel = nodeLevel + (level - moveNodeLevel);
                                    AddMoveDossierDocuments(item, moveDossierDetails, newLevel, DossierDocumentType.Header);
                                }
                                else
                                {
                                    isMove = false;
                                }
                            }
                        }
                    }
                }
            }
            return moveDossierDetails;
        }

        /// <summary>
        /// Adds the move dossier documents.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="moveDossierDetails">The move dossier details.</param>
        /// <param name="level">The level.</param>
        /// <param name="dossierDocumentType">Type of the dossier document.</param>
        private static void AddMoveDossierDocuments(DossierData dossierData, ICollection<DossierData> moveDossierDetails, int level, string dossierDocumentType)
        {
            var moveDossierDetail = new DossierData
            {
                DossierDocumentId = dossierData.DossierDocumentId,
                HeaderName = string.Equals(dossierDocumentType, DossierDocumentType.Header, StringComparison.OrdinalIgnoreCase) ? dossierData.HeaderName : string.Empty,
                Level = level,
                DossierItemId = dossierData.DossierItemId,
                DocumentType = dossierData.DocumentType,
                Operation = SubDossierOperation.Update
            };
            moveDossierDetails.Add(moveDossierDetail);
        }

        /// <summary>
        /// Adds the structured documents.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="structuredDossierDetails">The structured dossier details.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        /// <param name="dossierDocumentType">Type of the dossier document.</param>
        private static void AddStructuredDocuments(DossierData dossierData, ICollection<DossierData> structuredDossierDetails, int sortIndex, string dossierDocumentType)
        {
            var moveDossierDetail = new DossierData
            {
                DossierDocumentId = dossierData.DossierDocumentId,
                SortingPriority = sortIndex,
                HeaderName = string.Equals(dossierDocumentType, DossierDocumentType.Header, StringComparison.OrdinalIgnoreCase) ? dossierData.HeaderName : string.Empty,
                Level = dossierData.Level,
                DossierItemId = dossierData.DossierItemId,
                DocumentType = dossierData.DocumentType,
                Operation = SubDossierOperation.Update
            };
            structuredDossierDetails.Add(moveDossierDetail);
        }

        /// <summary>
        /// Appends the documents.
        /// </summary>
        /// <param name="structuredDossierDetails">The structured dossier details.</param>
        /// <param name="moveDossierDetails">The move dossier details.</param>
        /// <param name="sortIndex">Index of the sort.</param>
        private static void AppendDocuments(ICollection<DossierData> structuredDossierDetails, ICollection<DossierData> moveDossierDetails, ref int sortIndex)
        {
            foreach (var moveDossierDetail in moveDossierDetails)
            {
                var dossierDetail = new DossierData
                {
                    DossierDocumentId = moveDossierDetail.DossierDocumentId,
                    SortingPriority = sortIndex,
                    HeaderName = moveDossierDetail.HeaderName,
                    Level = moveDossierDetail.Level,
                    DossierItemId = moveDossierDetail.DossierItemId,
                    DocumentType = moveDossierDetail.DocumentType,
                    Operation = SubDossierOperation.Update
                };
                structuredDossierDetails.Add(dossierDetail);
                sortIndex += 1;
            }
        }

        #endregion
    }
}
