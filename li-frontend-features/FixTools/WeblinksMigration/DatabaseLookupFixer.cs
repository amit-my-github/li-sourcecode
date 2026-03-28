using LI.Common.General;
using LI.CommonAPI.Extensions;
using LI.DataAccess;
using LI.Model.BusinessModel.Dossier;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using WeblinksMigration.Logging;
using WeblinksMigration.Model;

namespace WeblinksMigration
{
    /// <summary>
    /// Lookup fixer class
    /// </summary>
    public class DatabaseLookupFixer : ILookupFixer
    {
        #region Member variables

        /// <summary>
        /// The _crab processor
        /// </summary>
        private readonly ICrabProcessor _crabProcessor;

        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseLookupFixer" /> class.
        /// </summary>
        /// <param name="crabProcessor">The crab processor.</param>
        public DatabaseLookupFixer(ICrabProcessor crabProcessor)
        {
            _crabProcessor = crabProcessor;
        }

        #endregion

        #region Member variables

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fixes the by lookup.
        /// </summary>
        /// <param name="dossierIds"></param>
        public void Run(List<long> dossierIds)
        {

            var weblinkResults = GetWedlinkData(dossierIds);
            if (weblinkResults.HasData())
            {
                Logger.Info(new LogData { Message = string.Format("Total {0} weblink(s) documents found for migration.", weblinkResults.Tables[0].Rows.Count) });

                foreach (DataRow weblinkItems in weblinkResults.Tables[0].Rows)
                {
                    try
                    {
                        if (weblinkItems.Field<bool>("MarkDeleted") != true)
                        {
                            Logger.Info(new LogData { Message = @"Weblink processing started.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId") });
                            var addDossierDocuments = new List<DossierNoteDocument>();
                            var attachedNoteCount = 0;
                            var attachedNotes = GetAttachedNotes(weblinkItems.Field<long>("ID"));
                            if (attachedNotes.HasData())
                            {
                                attachedNoteCount = attachedNotes.Tables[0].Rows.Count;
                            }
                            long noteId;
                            DossierNote dossierNote;
                            DossierNoteDocument dossierNoteDocument;
                            switch (attachedNoteCount)
                            {
                                case 0:
                                    noteId = AddDossierNote(weblinkItems, attachedNoteCount);
                                    dossierNoteDocument = ConstructDossierDocument(weblinkItems, noteId);
                                    addDossierDocuments.Add(dossierNoteDocument);
                                    Post(addDossierDocuments, Enums.ActionType.upload.ToString(), weblinkItems.Field<string>("Name"));
                                    Logger.Info(new LogData { Message = @"Migrated weblink posted in solr.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    if (noteId > 0)
                                    {
                                        UpdateDossierDoc(weblinkItems.Field<long>("DossierID"), weblinkItems.Field<long>("ID"), noteId);
                                        Logger.Info(new LogData { Message = @"Migrated weblink reference updated in DossierDoc .", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    }
                                    break;
                                case 1:
                                    var note = attachedNotes.Tables[0].AsEnumerable().First();
                                    noteId = note.Field<long>("ID");
                                    dossierNote = ConstructNote(weblinkItems, noteId);
                                    dossierNote.Title = weblinkItems.Field<string>("Title");
                                    dossierNote.Text = note.Field<string>("Title") + ' ' + note.Field<string>("Text");
                                    UpdateDossierNote(dossierNote, attachedNoteCount);
                                    Logger.Info(new LogData { Message = @"Single Attached note " + note.Field<string>("Title") + "  reference updated in DossierNote.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    dossierNoteDocument = ConstructDossierDocument(weblinkItems, noteId);
                                    dossierNoteDocument.Title = dossierNote.Title;
                                    dossierNoteDocument.Text = dossierNote.Text;
                                    if (addDossierDocuments.HasItem())
                                    {
                                        addDossierDocuments.Clear();
                                    }
                                    addDossierDocuments.Add(dossierNoteDocument);
                                    Post(addDossierDocuments, Enums.ActionType.update.ToString(), weblinkItems.Field<string>("Name"));
                                    Logger.Info(new LogData { Message = @"Migrated weblink posted in Solr.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    UpdateDossierDoc(weblinkItems.Field<long>("DossierID"), weblinkItems.Field<long>("ID"), dossierNote.Id);
                                    Logger.Info(new LogData { Message = @"Migrated weblink reference updated in DossierDoc .", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    break;
                                default:
                                    noteId = AddDossierNote(weblinkItems, attachedNoteCount);
                                    dossierNoteDocument = ConstructDossierDocument(weblinkItems, noteId);
                                    addDossierDocuments.Add(dossierNoteDocument);
                                    Post(addDossierDocuments, Enums.ActionType.upload.ToString(), weblinkItems.Field<string>("Name"));
                                    Logger.Info(new LogData { Message = @"Migrated weblink posted in Solr.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                    if (noteId > 0)
                                    {
                                        UpdateDossierDoc(weblinkItems.Field<long>("DossierID"), weblinkItems.Field<long>("ID"), noteId);
                                    }
                                    var dossierDocument = new Model.DossierDocument();
                                    if (attachedNoteCount > 1)
                                    {
                                        foreach (DataRow attachedNodeItems in attachedNotes.Tables[0].Rows)
                                        {
                                            noteId = attachedNodeItems.Field<long>("ID"); //NoteID
                                            dossierNote = ConstructNote(weblinkItems, noteId);
                                            dossierNote.MigratedWeblinkId = null;
                                            dossierNote.MigratedNoteParentWeblinkId = weblinkItems.Field<long>("WeblinkId");
                                            dossierNote.PublicationDate = null;
                                            dossierNote.Authors = string.Empty;
                                            dossierNote.Link = string.Empty;
                                            dossierNote.IsPublic = attachedNodeItems.Field<bool>("IsPublic");
                                            dossierNote.Status = attachedNodeItems.Field<string>("Status");
                                            UpdateDossierNote(dossierNote, attachedNoteCount);
                                            Logger.Info(new LogData { Message = @"Attached note " + attachedNodeItems.Field<string>("Title") + "  reference updated in DossierNote.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId"), NoteId = noteId });
                                            dossierDocument.DossierId = weblinkItems.Field<long>("DossierID");
                                            dossierDocument.DocAddedDate = attachedNodeItems.Field<DateTime>("DateAdded");
                                            dossierDocument.IsDocRefDoc = false;
                                            dossierDocument.DocumentType = Enums.DossierDocType.NOTE.ToString();
                                            dossierDocument.SortingPriority = GetMinSortingPrio(weblinkItems.Field<long>("DossierID"));
                                            dossierDocument.DossierNoteId = noteId;
                                            AddDossierDoc(dossierDocument);
                                        }
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            Logger.Info(new LogData { Message = @"Dossier has been deleted so removed the related weblink entries for Weblink.", WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId") });
                            RemoveWeblinks(weblinkItems.Field<long>("WeblinkId"));
                        }

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(new LogData { Message = ex.ToString(), WeblinkId = weblinkItems.Field<long>("WeblinkId"), WeblinkTitle = weblinkItems.Field<string>("Title"), DossierId = weblinkItems.Field<long>("DossierId"), UserId = weblinkItems.Field<int>("UserId") });
                    }
                }
            }
            else
            {
                Logger.Warning(new LogData { Message = "No weblink(s) documents found for migration." });
            }
        }

        /// <summary>
        /// Gets the wedlink data.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns resultset which contain weblinks data for migration
        /// </returns>
        private DataSet GetWedlinkData(List<long> dossierIds)
        {
            var sql = "Select Dossier.ID as DossierId,Dossier.UserID,DossierDoc.ID ,UploadedDossierDoc.ID as WeblinkId,UploadedDossierDoc.Title,UploadedDossierDoc.Authors,UploadedDossierDoc.Publicationdate,DossierDoc.DocAddedDate,UploadedDossierDoc.URL,Company.Name,Dossier.MarkDeleted ";
            sql += " from Dossier inner join DossierDoc on Dossier.ID= DossierDoc.DossierID inner join UploadedDossierDoc on DossierDoc.UploadedDossierDocID = UploadedDossierDoc.id ";
            sql += "INNER JOIN AppUser ON AppUser.UserID=Dossier.UserID ";
            sql += "INNER JOIN Company ON AppUser.CompID=Company.CompID ";
            sql += " Where DossierDoc.DocType='" + Enums.DossierDocType.UPLOADED + "'";

            if (dossierIds.HasItem())
            {
                var selectedDossierIds = string.Join(",", dossierIds.Select(itm => itm.ToString(CultureInfo.InvariantCulture)).ToList());
                sql += " AND Dossier.ID IN (" + selectedDossierIds + " )  ";
            }
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {   
                return db.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Gets the allatched note.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns resultset which contain attached note data
        /// </returns>
        private DataSet GetAttachedNotes(long dossierDocId)
        {
            const string sql = "Select ID,Title,Text,DateAdded,IsPublic,[Status] from DossierNote where DossierDocID =@DossierDocID";
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                db.AddParameter("@DossierDocID", dossierDocId);
                return db.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Adds the dossierr note.
        /// </summary>
        /// <param name="weblinkItems">The weblink items.</param>
        /// <param name="attachedNotes">The attached notes.</param>
        /// <returns>
        /// Returns newely added identifier
        /// </returns>
        private long AddDossierNote(DataRow weblinkItems, int attachedNotes)
        {
            var dossierNoteData = new DossierNote { Title = weblinkItems.Field<string>("Title"), Text = String.Empty, IsPublic = true, UserId = weblinkItems.Field<int>("UserID"), Status = Enums.DossierNoteStatus.PENDING.ToString(), SortPriority = 0, UuId = Guid.NewGuid().ToString(), DateAdded = weblinkItems.Field<DateTime>("DocAddedDate"), MigratedWeblinkDossierId = weblinkItems.Field<long>("DossierID"), Authors = weblinkItems.Field<string>("Authors"), Link = weblinkItems.Field<string>("URL") };
            if (weblinkItems["PublicationDate"] != DBNull.Value)
            {
                dossierNoteData.PublicationDate = weblinkItems.Field<DateTime>("PublicationDate");
            }
            if (attachedNotes > 1)
            {
                dossierNoteData.MigratedNoteParentWeblinkId = weblinkItems.Field<long>("WeblinkId");
            }
            else
            {
                dossierNoteData.MigratedWeblinkId = weblinkItems.Field<long>("WeblinkId");
            }
            var noteId = GetMigratedWedlinkNoteId(weblinkItems.Field<long>("DossierID"), dossierNoteData.MigratedWeblinkId, dossierNoteData.MigratedNoteParentWeblinkId);
            return noteId > 0 ? noteId : AddNote(dossierNoteData);
        }

        /// <summary>
        /// Adds the dossier note.
        /// </summary>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <returns>
        /// Returns inserted noteId
        /// </returns>
        private long AddNote(DossierNote dossierNoteData)
        {
            long dossierNoteId = 0;
            string sql = "INSERT INTO DossierNote ";
            sql += "(UserID, Uuid, DocumentID, DossierDocID, Title, Text, DateAdded,Status, IsPublic, SortPrio,MigratedWeblinkId,MigratedWeblinkDossierId,MigratedNoteParentWeblinkId,URL,Authors,PublicationDate) ";
            sql += "VALUES(@UserID,@Uuid,@DocumentID,@DossierDocID,@Title,@Text,@DateAdded,@Status,@IsPublic,@SortPrio,@MigratedWeblinkId,@MigratedWeblinkDossierId,@MigratedNoteParentWeblinkId,@URL,@Authors,@PublicationDate); SELECT SCOPE_IDENTITY();";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@UserID", dossierNoteData.UserId);
                objDb.AddParameter("@Uuid", dossierNoteData.UuId);
                objDb.AddParameter("@Title", dossierNoteData.Title);
                objDb.AddParameter("@Text", dossierNoteData.Text);
                objDb.AddParameter("@DateAdded", dossierNoteData.DateAdded);
                objDb.AddParameter("@Status", dossierNoteData.Status);
                objDb.AddParameter("@IsPublic", dossierNoteData.IsPublic);
                objDb.AddParameter("@SortPrio", dossierNoteData.SortPriority);
                objDb.AddParameter("@MigratedWeblinkDossierId", dossierNoteData.MigratedWeblinkDossierId);
                if (!string.IsNullOrWhiteSpace(dossierNoteData.DocumentId))
                {
                    objDb.AddParameter("@DocumentID", dossierNoteData.DocumentId);
                }
                else
                {
                    objDb.AddParameter("@DocumentID", DBNull.Value);
                }
                if (dossierNoteData.DossierDocId > 0)
                {
                    objDb.AddParameter("@DossierDocID", dossierNoteData.DossierDocId);
                }
                else
                {
                    objDb.AddParameter("@DossierDocID", DBNull.Value);
                }

                if (dossierNoteData.MigratedNoteParentWeblinkId.HasValue)
                {
                    objDb.AddParameter("@MigratedNoteParentWeblinkId", dossierNoteData.MigratedNoteParentWeblinkId);
                }
                else
                {
                    objDb.AddParameter("@MigratedNoteParentWeblinkId", DBNull.Value);
                }
                if (dossierNoteData.MigratedWeblinkId.HasValue)
                {
                    objDb.AddParameter("@MigratedWeblinkId", dossierNoteData.MigratedWeblinkId);
                }
                else
                {
                    objDb.AddParameter("@MigratedWeblinkId", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Authors))
                {
                    objDb.AddParameter("@Authors", dossierNoteData.Authors);
                }
                else
                {
                    objDb.AddParameter("@Authors", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Link))
                {
                    objDb.AddParameter("@URL", dossierNoteData.Link);
                }
                else
                {
                    objDb.AddParameter("@URL", DBNull.Value);
                }
                if (dossierNoteData.PublicationDate.HasValue)
                {
                    objDb.AddParameter("@PublicationDate", dossierNoteData.PublicationDate.Value);
                }
                else
                {
                    objDb.AddParameter("@PublicationDate", DBNull.Value);
                }
                var obj = objDb.ExecuteScalar(sql);
                if (obj != null)
                {
                    dossierNoteId = Convert.ToInt64(obj);
                }
            }
            return dossierNoteId;
        }

        /// <summary>
        /// Constructs the dossier document.
        /// </summary>
        /// <param name="weblinkItems">The weblink items.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns dossier  document
        /// </returns>
        private DossierNoteDocument ConstructDossierDocument(DataRow weblinkItems, long noteId)
        {
            var dossierNoteDocument = new DossierNoteDocument { IsPublic = true, Link = weblinkItems.Field<string>("URL"), UserId = weblinkItems.Field<int>("UserID"), DossierId = weblinkItems.Field<long>("DossierId"), Author = weblinkItems.Field<string>("Authors"), Title = weblinkItems.Field<string>("Title"), NoteId = noteId };
            if (weblinkItems["Publicationdate"] != DBNull.Value)
            {
                dossierNoteDocument.PublicationDate = weblinkItems.Field<DateTime>("Publicationdate");
            }
            return dossierNoteDocument;
        }

        /// <summary>
        /// Constructs the note.
        /// </summary>
        /// <param name="weblinkItems">The weblink items.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns Dossier note
        /// </returns>
        private DossierNote ConstructNote(DataRow weblinkItems, long noteId)
        {
            var dossierNote = new DossierNote { Id = noteId, Status = Enums.DossierNoteStatus.PENDING.ToString(), IsPublic = true, MigratedWeblinkDossierId = weblinkItems.Field<long>("DossierId"), MigratedWeblinkId = weblinkItems.Field<long>("WeblinkId"), Link = weblinkItems.Field<string>("URL"), Authors = weblinkItems.Field<string>("Authors"), DossierDocId = null };
            if (weblinkItems["PublicationDate"] != DBNull.Value)
            {
                dossierNote.PublicationDate = weblinkItems.Field<DateTime>("PublicationDate");
            }
            return dossierNote;
        }

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        private void UpdateDossierDoc(long dossierId, long id, long dossierNoteId)
        {
            const string sql = "Update DossierDoc Set UploadedDossierDocID=@UploadedDossierDocID,DocType=@DocType, DossierNoteID=@DossierNoteID Where ID=@ID AND DossierID=@DossierID";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@UploadedDossierDocID", DBNull.Value);
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@DossierNoteID", dossierNoteId);
                objDb.AddParameter("@ID", id);
                objDb.AddParameter("@DocType", Enums.DossierDocType.NOTE.ToString());

                objDb.ExecuteNonQuery(sql);
            }
        }

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <param name="attachedNoteCount">The attached note count.</param>
        private void UpdateDossierNote(DossierNote dossierNoteData, int attachedNoteCount)
        {
            string sql = attachedNoteCount == 1 ? "Update DossierNote Set DossierDocID=@DossierDocID,Status=@Status,IsPublic=@IsPublic,MigratedWeblinkId=@MigratedWeblinkId,MigratedWeblinkDossierId=@MigratedWeblinkDossierId,MigratedNoteParentWeblinkId=@MigratedNoteParentWeblinkId,URL=@URL,Authors=@Authors,Publicationdate=@PublicationDate,Title=@Title,Text=@Text Where ID=@ID" : "Update DossierNote Set DossierDocID=@DossierDocID,Status=@Status,IsPublic=@IsPublic,MigratedWeblinkId=@MigratedWeblinkId,MigratedWeblinkDossierId=@MigratedWeblinkDossierId,MigratedNoteParentWeblinkId=@MigratedNoteParentWeblinkId,URL=@URL,Authors=@Authors,Publicationdate=@PublicationDate Where ID=@ID";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@ID", dossierNoteData.Id);
                objDb.AddParameter("@Status", dossierNoteData.Status);
                objDb.AddParameter("@IsPublic", dossierNoteData.IsPublic);
                objDb.AddParameter("@MigratedWeblinkDossierId", dossierNoteData.MigratedWeblinkDossierId);
                if (dossierNoteData.DossierDocId != null)
                {
                    objDb.AddParameter("@DossierDocID", dossierNoteData.DossierDocId);
                }
                else
                {
                    objDb.AddParameter("@DossierDocID", DBNull.Value);
                }
                if (dossierNoteData.MigratedWeblinkId.HasValue)
                {
                    objDb.AddParameter("@MigratedWeblinkId", dossierNoteData.MigratedWeblinkId);
                }
                else
                {
                    objDb.AddParameter("@MigratedWeblinkId", DBNull.Value);
                }
                if (dossierNoteData.MigratedNoteParentWeblinkId.HasValue)
                {
                    objDb.AddParameter("@MigratedNoteParentWeblinkId", dossierNoteData.MigratedNoteParentWeblinkId);
                }
                else
                {
                    objDb.AddParameter("@MigratedNoteParentWeblinkId", DBNull.Value);
                }

                if (!string.IsNullOrWhiteSpace(dossierNoteData.Authors))
                {
                    objDb.AddParameter("@Authors", dossierNoteData.Authors);
                }
                else
                {
                    objDb.AddParameter("@Authors", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Link))
                {
                    objDb.AddParameter("@URL", dossierNoteData.Link);
                }
                else
                {
                    objDb.AddParameter("@URL", DBNull.Value);
                }
                if (dossierNoteData.PublicationDate.HasValue)
                {
                    objDb.AddParameter("@PublicationDate", dossierNoteData.PublicationDate.Value);
                }
                else
                {
                    objDb.AddParameter("@PublicationDate", DBNull.Value);
                }
                if (attachedNoteCount == 1)
                {
                    objDb.AddParameter("@Title", dossierNoteData.Title);
                    objDb.AddParameter("@Text", dossierNoteData.Text);
                }
                objDb.ExecuteNonQuery(sql);
            }
        }

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierDocument">The dossier document.</param>
        private void AddDossierDoc(Model.DossierDocument dossierDocument)
        {
            string sql = "INSERT INTO DossierDoc ";
            sql += "(DossierID, DocAddedDate, IsDocRefDoc, DocType, SortingPrio, DossierNoteID) ";
            sql += "VALUES(@DossierID,@DocAddedDate,@IsDocRefDoc,@DocType,@SortingPriority,@DossierNoteID); ";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierDocument.DossierId);
                objDb.AddParameter("@DocAddedDate", dossierDocument.DocAddedDate);
                objDb.AddParameter("@IsDocRefDoc", dossierDocument.IsDocRefDoc);
                objDb.AddParameter("@DocType", dossierDocument.DocumentType);
                objDb.AddParameter("@SortingPriority", dossierDocument.SortingPriority);
                objDb.AddParameter("@DossierNoteID", dossierDocument.DossierNoteId);
                objDb.ExecuteNonQuery(sql);
            }

        }

        /// <summary>
        /// Post the specified dossier note documents.
        /// </summary>
        /// <param name="dossierNoteDocuments">The dossier note documents.</param>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        private void Post(List<DossierNoteDocument> dossierNoteDocuments, string action, string customerName)
        {
            _crabProcessor.Action = action;
            _crabProcessor.CustomerName = customerName;
            _crabProcessor.Process(dossierNoteDocuments);

        }


        /// <summary>
        /// Gets the minimum sorting prio.
        /// </summary>
        /// <param name="dossierId">The doss identifier.</param>
        /// <returns>
        /// Returns minimum sorting prority for new note
        /// </returns>
        public int GetMinSortingPrio(long dossierId)
        {
            DataSet ds;
            const string sql = "select min(IsNull(SortingPrio,0)) as SortingPrio from DossierDoc where DossierID=@DossierID ";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                ds = objDb.ExecuteDataSet(sql);
            }
            if (ds.HasData())
            {
                var sortPrio = ds.Tables[0].Rows[0].Field<int>("SortingPrio") - 1;
                if (sortPrio == -1)
                {
                    sortPrio = -2;
                }
                return sortPrio;
            }
            return 0;
        }


        /// <summary>
        /// Removes the weblinks.
        /// </summary>
        /// <param name="weblinkId">The weblink identifier.</param>
        private void RemoveWeblinks(long weblinkId)
        {
            string sql = "Delete from DossierNote where DossierDocID in (Select ID from DossierDoc where UploadedDossierDocID=@WeblinkId)";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@WeblinkId", weblinkId);
                objDb.ExecuteNonQuery(sql);
            }
            sql = "Delete from DossierDocTag where DossierDocID in ( Select ID from DossierDoc where UploadedDossierDocID=@WeblinkId)";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@WeblinkId", weblinkId);
                objDb.ExecuteNonQuery(sql);
            }
            sql = "Delete from DossierDoc where UploadedDossierDocID=@WeblinkId";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@WeblinkId", weblinkId);
                objDb.ExecuteNonQuery(sql);
            }
        }

        /// <summary>
        /// Gets the migrated wedlink note identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="migratedNoteWeblinkId">The migrated note weblink identifier.</param>
        /// <param name="migratedNoteParentWeblinkId">The migrated note parent weblink identifier.</param>
        /// <returns>
        /// Returns already migrated weblink noteId
        /// </returns>
        private long GetMigratedWedlinkNoteId(long dossierId, long? migratedNoteWeblinkId, long? migratedNoteParentWeblinkId)
        {
            DataSet dsNoteId;
            long noteId = 0;
            string sql = migratedNoteWeblinkId.HasValue ? "Select ID from DossierNote where MigratedWeblinkDossierId=@DossierId and MigratedWeblinkId=@MigratedWeblinkId " : "Select ID from DossierNote where MigratedWeblinkDossierId=@DossierId and MigratedNoteParentWeblinkId=@MigratedNoteParentWeblinkId ";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                if (migratedNoteWeblinkId.HasValue)
                {
                    objDb.AddParameter("@MigratedWeblinkId", migratedNoteWeblinkId.Value);
                }
                else
                {
                    if (migratedNoteParentWeblinkId.HasValue)
                    {
                        objDb.AddParameter("@MigratedNoteParentWeblinkId", migratedNoteParentWeblinkId.Value);
                    }
                }
                dsNoteId = objDb.ExecuteDataSet(sql);
            }
            if (dsNoteId.HasData())
            {
                noteId = dsNoteId.Tables[0].Rows[0].Field<long>("ID");
            }
            return noteId;
        }

        #endregion
    }
}