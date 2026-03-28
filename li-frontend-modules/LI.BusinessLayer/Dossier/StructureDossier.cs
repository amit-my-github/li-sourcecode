using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Class for structure dossier functionality
    /// </summary>
    public class StructureDossier : BusinessBase, IStructureDossier
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureDossier"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        public StructureDossier(string subSiteCode, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, IDossierAuthorization dossierAuthorization)
        {
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierAuthorization = dossierAuthorization;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the sub dossier list for move document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns list of sub dossier for move document.
        /// </returns>
        public SubDossierDetailsForMoveResponse GetSubDossierDetailsForMove(long dossierId, long subDossierId)
        {
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var subDossierData = _dossierRepository.GetSubDossiers(dossierId);
            if (subDossierData != null && subDossierData.Tables[0] != null && subDossierData.Tables[0].Rows.Count > 0)
            {
                var response = new SubDossierDetailsForMoveResponse();
                var subDossierList = new List<SubDossierData>();
                FillUnassignedSection(subDossierList);
                var dr = subDossierData.Tables[0].Select();
                subDossierList.AddRange(dr.Select(item => new SubDossierData
                {
                    Id = Convert.ToInt64(item["HeaderId"], CultureInfo.InvariantCulture),
                    SubDossierDocumentId = Convert.ToInt64(item["ID"], CultureInfo.InvariantCulture),
                    SubDossierTitle = item["Name"].ToString(),
                    SubDossierLevel = Convert.ToInt16(item["Level"], CultureInfo.InvariantCulture)
                }));
                response.SubDossierList = subDossierList;
                if (subDossierId > 0)
                {
                    response.SubDossierDepth = GetSubDossierDepth(subDossierData.Tables[0], subDossierId);
                }
                return response;
            }
            return null;
        }

        /// <summary>
        /// Fills the unassigned section.
        /// </summary>
        /// <param name="subDossierList">The sub dossier list.</param>
        private void FillUnassignedSection(ICollection<SubDossierData> subDossierList)
        {
            var unassignedSection = new SubDossierData
            {
                Id = -1,
                SubDossierDocumentId = -1,
                SubDossierTitle = TextResourceManager.GetResource(TextResourceKeys.DossierDefaultSection, UiCultureCode),
                SubDossierLevel = 0
            };
            subDossierList.Add(unassignedSection);
        }

        /// <summary>
        /// Gets the existing dossier list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <param name="isOnlyNoteMove">if only note move set true otherwise false.</param>
        /// <returns>
        /// Returns Existing dossiers data model
        /// </returns>
        public ExistingDossiersData GetExistingDossierList(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove)
        {
            var dossierList = GetExistingDossiers(userId, excludedDossierId, isCollection, isOnlyNoteMove);
            var existingDossiersDataModel = GetExistingDossierListStructure(dossierList);
            return existingDossiersDataModel;
        }

        /// <summary>
        /// Removes the empty sub dossier.
        /// </summary>
        /// <param name="isExportDossierCall">if set to True, if is export dossier call otherwise, false.</param>
        /// <param name="dossierHeaderData">The dossier header data.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>Returns result after removing empty sub dossier.</returns>
        public DataSet RemoveEmptySubDossier(bool isExportDossierCall, DataSet dossierHeaderData, ICollection<Model.BusinessModel.SearchV2.Document> documents)
        {
            var finalResult = dossierHeaderData.Clone();
            if (isExportDossierCall && dossierHeaderData.HasData() && documents != null && documents.Count > 0)
            {
                var rowNumber = 0;
                foreach (DataRow dataRow in dossierHeaderData.Tables[0].Rows)
                {
                    var currentSubDossierSortingPriority = dataRow.Field<int>("SortingPrio");
                    var currentLevel = dataRow.Field<int>("Level");
                    var nextDocument = dossierHeaderData.Tables[0].Select("SortingPrio > " + currentSubDossierSortingPriority.ToString(CultureInfo.InvariantCulture) + " AND Level <= " + currentLevel.ToString(CultureInfo.InvariantCulture)).OrderBy(f => f["SortingPrio"]).FirstOrDefault();
                    int? nextSubDossierSortingPriority = null;
                    if (nextDocument != null)
                    {
                        nextSubDossierSortingPriority = nextDocument.Field<int?>("SortingPrio");
                    }
                    var documentCount = documents.Count(x => x.DossierSearchInformation.DossierSortingPriority > currentSubDossierSortingPriority);
                    if (nextSubDossierSortingPriority.HasValue)
                    {
                        documentCount = documents.Count(x => x.DossierSearchInformation.DossierSortingPriority > currentSubDossierSortingPriority && x.DossierSearchInformation.DossierSortingPriority < nextSubDossierSortingPriority.Value);
                    }
                    if (documentCount > 0)
                    {
                        finalResult.Tables[0].ImportRow(dossierHeaderData.Tables[0].Rows[rowNumber]);
                    }
                    rowNumber++;
                }
                return finalResult;
            }
            return dossierHeaderData;
        }

        /// <summary>
        /// Fills the archive dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="archiveDossierId">The archive dossier identifier.</param>
        /// <param name="isAllowDeletionAfterNewsletterSent">is allow deletion after newsletter sent is set to <c>true</c>.</param>
        public void FillArchiveDossier(long dossierId, long archiveDossierId, bool isAllowDeletionAfterNewsletterSent)
        {
            if (isAllowDeletionAfterNewsletterSent)
            {
                _dossierDocRepository.MoveToArchiveDossier(dossierId, archiveDossierId);
            }
            else
            {
                _dossierDocRepository.CopyToArchiveDossier(dossierId, archiveDossierId);
                _dossierDocRepository.ChangePublicDossierNote(dossierId);
            }
        }

        /// <summary>
        /// Gets the existing dossier list structure.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns Existing dossiers data model
        /// </returns>
        private ExistingDossiersData GetExistingDossierListStructure(DataSet dossierList)
        {
            var dossier = new ExistingDossiersData();
            if (dossierList.HasData())
            {
                var dossiers = SetExistingDossierStructure(dossierList);
                dossier.ExistingRecentDossiers = FillExistingDossier(dossiers, true);
                dossier.ExistingOtherDossiers = FillExistingDossier(dossiers, false);
            }
            return dossier;
        }

        /// <summary>
        /// Sets the existing dossier structure.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns Data set of existing dossier structure
        /// </returns>
        private static DataSet SetExistingDossierStructure(DataSet dossierList)
        {
            var dossiers = dossierList;
            var stkList = new Stack<Tuple<string, string>>();
            var lastLevel = 0;
            var lastDossier = 0;
            if (dossiers.HasData() && dossiers.HasData(1))
            {
                var header = dossiers.Tables[1];
                header.Columns.Add("parentId", typeof(int));
                foreach (DataRow dr in dossiers.Tables[1].Rows)
                {
                    if (lastDossier != Convert.ToInt32(dr["DossierID"], CultureInfo.InvariantCulture))
                    {
                        stkList.Clear();
                    }
                    lastDossier = Convert.ToInt32(dr["DossierID"], CultureInfo.InvariantCulture);

                    if (Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture) == 1)
                    {
                        dr["parentId"] = DBNull.Value;
                        stkList.Clear();
                        stkList.Push(Tuple.Create(dr["Level"].ToString(), dr["DossierDocID"].ToString()));
                        lastLevel = 1;
                    }
                    else
                    {
                        if (lastLevel < Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture))
                        {
                            RedefineLevelAndSetParent(stkList, dr);
                            stkList.Push(Tuple.Create(dr["Level"].ToString(), dr["DossierDocID"].ToString()));
                            lastLevel = Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture);
                        }
                        else if (lastLevel > Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture))
                        {
                            while (stkList.Count >= Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture))
                            {
                                stkList.Pop();
                            }
                            RedefineLevelAndSetParent(stkList, dr);
                            stkList.Push(Tuple.Create(dr["Level"].ToString(), dr["DossierDocID"].ToString()));
                            lastLevel = Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            if (stkList.Count > 0)
                            {
                                stkList.Pop();
                            }
                            RedefineLevelAndSetParent(stkList, dr);
                            lastLevel = Convert.ToInt32(dr["Level"], CultureInfo.InvariantCulture);
                            stkList.Push(Tuple.Create(dr["Level"].ToString(), dr["DossierDocID"].ToString()));
                        }
                    }
                }
            }
            return dossiers;
        }

        /// <summary>
        /// Redefines the level and set parent.
        /// </summary>
        /// <param name="stkList">The STK list.</param>
        /// <param name="dr">The dr.</param>
        private static void RedefineLevelAndSetParent(Stack<Tuple<string, string>> stkList, DataRow dr)
        {
            if (stkList.Count > 0)
            {
                dr["parentId"] = stkList.Peek().Item2;
            }
            else
            {
                dr["parentId"] = DBNull.Value;
                dr["Level"] = 1;
            }
        }

        /// <summary>
        /// Fills the existing sub dossier list.
        /// </summary>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <param name="subDossier">The sub dossier.</param>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <param name="parentDossierId">The parent dossier identifier.</param>
        private void FillExistingSubDossierList(long? dossierDocumentId, ExistingDossiersResponse subDossier, DataSet subDossierData, long parentDossierId)
        {
            var drChild = subDossierData.Tables[1].Rows.Cast<DataRow>().Where(item => !Convert.IsDBNull(item["parentId"]) && Convert.ToInt32(item["parentId"], CultureInfo.InvariantCulture) == dossierDocumentId).Select(row => new ExistingDossiersResponse
            {
                DossierDocId = Convert.ToInt64(row["DossierDocID"], CultureInfo.InvariantCulture),
                Name = row["DossierHeaderName"].ToString(),
                SubDossierId = Convert.ToInt64(row["DossierHeaderID"], CultureInfo.InvariantCulture)
            }).ToList();
            foreach (var response in drChild)
            {
                var existingDossiersResponse = new ExistingDossiersResponse
                {
                    Name = response.Name,
                    DossierDocId = response.DossierDocId,
                    DossierId = parentDossierId,
                    SubDossierId = response.SubDossierId
                };
                FillExistingSubDossierList(response.DossierDocId, existingDossiersResponse, subDossierData, parentDossierId);
                subDossier.ExistingDossierList.Add(existingDossiersResponse);
            }
        }

        /// <summary>
        /// Fills the existing dossier.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <param name="isCurrentDossiers">if set to <c>true</c> [is current dossiers].</param>
        /// <returns>
        /// Returns List of ExistingDossiersResponse model
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private List<ExistingDossiersResponse> FillExistingDossier(DataSet dossierList, bool isCurrentDossiers)
        {
            var recentlyUsedDossiersCount = ConfigurationParameter.RecentDossierListCount;
            var dossiers = new DataTable { Locale = CultureInfo.InvariantCulture };
            if (isCurrentDossiers)
            {
                dossiers = dossierList.Tables[0].AsEnumerable().Take(recentlyUsedDossiersCount).CopyToDataTable();
            }
            else
            {
                if (dossierList.Tables[0].Rows.Count > recentlyUsedDossiersCount)
                {
                    dossiers = dossierList.Tables[0].AsEnumerable().Skip(recentlyUsedDossiersCount).OrderBy(item => item["Name"]).CopyToDataTable();
                }
            }
            var existingDossierList = new List<ExistingDossiersResponse>();
            if (dossiers.HasRow())
            {
                foreach (DataRow dr in dossiers.Rows)
                {
                    var existingDossiersResponse = new ExistingDossiersResponse
                    {
                        DossierId = Convert.ToInt64(dr["Id"], CultureInfo.InvariantCulture),
                        Name = dr["DisplayName"].ToString()
                    };
                    existingDossiersResponse.ExistingDossierList.AddRange(FillExistingDossierResponseList(dossierList, Convert.ToInt64(dr["Id"], CultureInfo.InvariantCulture)));
                    existingDossierList.Add(existingDossiersResponse);
                }                
            }
            return existingDossierList;
        }

        /// <summary>
        /// Fills the existing dossier response list.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns List of existing dossier response
        /// </returns>
        private ICollection<ExistingDossiersResponse> FillExistingDossierResponseList(DataSet dossierList, long id)
        {
            var existingDossierList = new List<ExistingDossiersResponse>();
            if (dossierList.HasData(1))
            {
                var drSubDossier = dossierList.Tables[1].Rows.Cast<DataRow>().Where(item => Convert.ToInt64(item["DossierId"], CultureInfo.InvariantCulture) == id && Convert.ToInt64(item["Level"], CultureInfo.InvariantCulture) == 1).ToList();
                if (drSubDossier.HasItem())
                {
                    foreach (var drInnerDossier in drSubDossier)
                    {
                        var subDossier = new ExistingDossiersResponse
                        {
                            DossierDocId = Convert.ToInt64(drInnerDossier["DossierDocID"], CultureInfo.InvariantCulture),
                            SubDossierId = Convert.ToInt64(drInnerDossier["DossierHeaderID"], CultureInfo.InvariantCulture),
                            Name = drInnerDossier["DossierHeaderName"].ToString(),
                            DossierId = id
                        };
                        FillExistingSubDossierList(Convert.ToInt64(drInnerDossier["DossierDocID"], CultureInfo.InvariantCulture), subDossier, dossierList, subDossier.DossierId);
                        existingDossierList.Add(subDossier);
                    }
                }
            }
            return existingDossierList;
        }

        /// <summary>
        /// Gets the sub dossier depth.
        /// </summary>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns subdossier depth 
        /// </returns>
        private static int GetSubDossierDepth(DataTable subDossierData, long subDossierId)
        {
            var level = 0;
            var addRecords = false;
            var innerLevel = new List<int>();
            foreach (DataRow item in subDossierData.Rows)
            {
                if (level >= Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture) && addRecords)
                {
                    break;
                }
                if (Convert.ToInt32(item["ID"], CultureInfo.InvariantCulture) == subDossierId)
                {
                    level = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                    addRecords = true;
                }
                if (addRecords)
                {
                    innerLevel.Add(Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture));
                }
            }

            var depth = 0;
            if (innerLevel.Any())
            {
                depth = innerLevel.Max() - (level - 1);
            }
            return depth;
        }

        /// <summary>
        /// Gets existing dossier list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <param name="isOnlyNoteMove">if only note move set true otherwise false.</param>
        /// <returns>
        /// Returns dataset of existing dossier list
        /// </returns>
        private DataSet GetExistingDossiers(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove)
        {
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _dossierRepository.GetExistingDossiers(userId, excludedDossierId, isCollection, isOnlyNoteMove);
        }

        /// <summary>
        /// Gets the existing dossiers summary.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
        /// <returns>
        /// Returns Existing dossiers summary
        /// </returns>
        public ExistingDossiersSummary GetExistingDossiersSummary(int userId, long? excludedDossierId, bool isOnlyNoteMove)
        {
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var existingDossiersDetails = new ExistingDossiersSummary();
            var existingDossiers = _dossierRepository.GetExistingDossiersCount(userId, excludedDossierId, isOnlyNoteMove);
            if (existingDossiers > 0)
            {
                existingDossiersDetails.HasDossier = existingDossiers > 0;
            }
            var existingBookshelf = _dossierRepository.GetExistingBookshelfCount(userId, excludedDossierId, isOnlyNoteMove);
            if (existingBookshelf > 0)
            {
                existingDossiersDetails.HasBookshelf = existingBookshelf > 0;
            }
            return existingDossiersDetails;
        }

        /// <summary>
        /// Moves the dossier document.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status</returns>
        public string MoveDossierDocument(MoveDossierDocumentRequest requestData)
        {
            if (requestData != null)
            {
                var documentIds = new List<string>();
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long>(new[] { requestData.DossierId }), DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                if (requestData.Documents != null && requestData.Documents.Count > 0)
                {
                    documentIds = requestData.Documents.Where(x => !string.IsNullOrWhiteSpace(x.Id)).Select(x => x.Id).ToList();
                }
                var documentDetail = new Tuple<string, long?, long?>("0", 0, 0);
                if (!requestData.IsTopLevel)
                {
                    documentDetail = new Tuple<string, long?, long?>(!string.IsNullOrEmpty(requestData.DocumentId) ? requestData.DocumentId : "-1", requestData.SubDossierId, requestData.SubDossierDocumentId);
                }
                var selectedHeader = requestData.SubDossierId ?? -1;
                var sortingRequest = new DossierSortingRequest { DossierId = requestData.DossierId, PreviousDocument = documentDetail, UserSelectedHeaderId = selectedHeader };
                sortingRequest.DocumentIds.AddRange(documentIds);
                var response = DossierSorting(sortingRequest);
                return response;
            }
            return ResponseStatus.NoAccess;
        }

        /// <summary>
        /// Dossiers the sorting.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the status</returns>
        private string DossierSorting(DossierSortingRequest request)
        {
            _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierDocuments = _dossierDocRepository.GetDossierDocumentDetail(request.DossierId);
            if (dossierDocuments != null && dossierDocuments.Tables.Count > 0)
            {
                MoveDocument(dossierDocuments, request);
            }
            _dossierRepository.UpdateDossierLastChangeDate(request.DossierId);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Moves the document.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        /// <param name="dossierSortingRequest">The dossier sorting request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private void MoveDocument(DataSet dossierDocuments, DossierSortingRequest dossierSortingRequest)
        {
            var detectedAs = string.Empty;
            var movedDocumentRegularTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            var movedDocumentsRegular = dossierDocuments.Tables[0].AsEnumerable().Where(dr => dr["DocumentID"] != null && dossierSortingRequest.DocumentIds.Contains(dr["DocumentID"].ToString().Trim())).ToList();
            if (movedDocumentsRegular.Count > 0)
            {
                movedDocumentRegularTable = movedDocumentsRegular.CopyToDataTable();
            }
            var isInserted = false;
            var newSortPriority = 0;
            var finalDocumentTable = dossierDocuments.Tables[0].Clone();
            foreach (DataRow row in dossierDocuments.Tables[0].Rows)
            {
                if (IsSame(row.Field<long>("ID"), row["DocumentID"].ToString(), dossierSortingRequest.PreviousDocument, ref detectedAs))
                {
                    if (string.Equals(detectedAs, "topmost", StringComparison.OrdinalIgnoreCase))
                    {
                        if (dossierSortingRequest.UserSelectedHeaderId == -1 || dossierSortingRequest.UserSelectedHeaderId == -2)
                        {
                            if (!isInserted)
                            {
                                MoveDocuments(dossierSortingRequest.DocumentIds, movedDocumentRegularTable, ref newSortPriority, ref finalDocumentTable, ref isInserted);
                            }
                            if (!IsAllowToMove(movedDocumentRegularTable, row.Field<long>("ID")))
                            {
                                AddDocumentInFlow(row, ref finalDocumentTable, ref newSortPriority);
                            }
                        }
                        else if (row.Field<long>("ID") == dossierSortingRequest.UserSelectedHeaderId)
                        {
                            if (!IsAllowToMove(movedDocumentRegularTable, row.Field<long>("ID")))
                            {
                                AddDocumentInFlow(row, ref finalDocumentTable, ref newSortPriority);
                            }
                            if (!isInserted)
                            {
                                MoveDocuments(dossierSortingRequest.DocumentIds, movedDocumentRegularTable, ref newSortPriority, ref finalDocumentTable, ref isInserted);
                            }
                        }
                        else if (!IsAllowToMove(movedDocumentRegularTable, row.Field<long>("ID")))
                        {
                            AddDocumentInFlow(row, ref finalDocumentTable, ref newSortPriority);
                        }
                    }
                    else
                    {
                        if (!IsAllowToMove(movedDocumentRegularTable, row.Field<long>("ID")))
                        {
                            AddDocumentInFlow(row, ref finalDocumentTable, ref newSortPriority);
                        }
                        if (!isInserted)
                        {
                            MoveDocuments(dossierSortingRequest.DocumentIds, movedDocumentRegularTable, ref newSortPriority, ref finalDocumentTable, ref isInserted);
                        }
                    }
                }
                else if (!IsAllowToMove(movedDocumentRegularTable, row.Field<long>("ID")))
                {
                    AddDocumentInFlow(row, ref finalDocumentTable, ref newSortPriority);
                }
            }
            foreach (DataRow data in finalDocumentTable.Rows)
            {
                _dossierDocRepository.UpdateSortingPriority(data.Field<int>("SortingPrio"), data.Field<long>("ID"));
            }
        }

        /// <summary>
        /// Determines whether the specified dossier document identifier is same.
        /// </summary>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <param name="currentDocumentId">The current document identifier.</param>
        /// <param name="previousDocument">The previous document.</param>
        /// <param name="detectedAs">The detected as.</param>
        /// <returns>
        /// true, if the specified current dossier document is same otherwise return false.
        /// </returns>
        private static bool IsSame(long dossierDocumentId, string currentDocumentId, Tuple<string, long?, long?> previousDocument, ref string detectedAs)
        {
            if (previousDocument.Item2.HasValue && previousDocument.Item3.HasValue && previousDocument.Item2.Value == 0 && previousDocument.Item3.Value == 0)
            {
                detectedAs = "topmost";
                return true;
            }
            if (string.Equals(previousDocument.Item1, "-1", StringComparison.OrdinalIgnoreCase))
            {
                if (previousDocument.Item3.HasValue && previousDocument.Item3 == dossierDocumentId)
                {
                    detectedAs = "header";
                    return true;
                }
            }
            else if (string.Equals(previousDocument.Item1, currentDocumentId, StringComparison.OrdinalIgnoreCase))
            {
                detectedAs = "regular";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether is allow to move document.
        /// </summary>
        /// <param name="regularTable">The regular table.</param>
        /// <param name="currentId">The current identifier.</param>
        /// <returns>
        ///   true, if is allow to moved document specified regular table otherwise return false.
        /// </returns>
        /// 
        private static bool IsAllowToMove(DataTable regularTable, long currentId)
        {
            return regularTable != null && regularTable.AsEnumerable().Any(dr => dr.Field<long>("ID") == currentId);
        }

        /// <summary>
        /// Moves the documents.
        /// </summary>
        /// <param name="documentIds">The documents ids.</param>
        /// <param name="movedDocsRegularTable">The moved documents regular table.</param>
        /// <param name="newSortPriority">The new sort priority.</param>
        /// <param name="finalDocumentTable">The final document table.</param>
        /// <param name="isInserted">if set to true,is inserted.</param>
        private static void MoveDocuments(ICollection<string> documentIds, DataTable movedDocsRegularTable, ref int newSortPriority, ref DataTable finalDocumentTable, ref bool isInserted)
        {
            foreach (var documentId in documentIds)
            {
                var moveDocumentDetail = movedDocsRegularTable.AsEnumerable().FirstOrDefault(dr => string.Equals(dr.Field<string>("DocumentID"), documentId, StringComparison.OrdinalIgnoreCase));
                if (moveDocumentDetail != null)
                {
                    newSortPriority += 1;
                    moveDocumentDetail["SortingPrio"] = newSortPriority;
                    finalDocumentTable.Rows.Add(moveDocumentDetail.ItemArray);
                    isInserted = true;
                }
            }
        }

        /// <summary>
        /// Adds the document in flow.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="finalDocumentTable">The final document table.</param>
        /// <param name="newSortPriority">The new sort priority.</param>
        private static void AddDocumentInFlow(DataRow row, ref DataTable finalDocumentTable, ref int newSortPriority)
        {
            newSortPriority += 1;
            row["SortingPrio"] = newSortPriority;
            finalDocumentTable.Rows.Add(row.ItemArray);
        }

        #endregion
    }
}