using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Dossier adjustment class.
    /// </summary>
    public class DossierAdjustment : BusinessBase, IDossierAdjustment
    {

        #region Member variables

        /// <summary>
        /// The dossier adjustment unit of work
        /// </summary>
        private readonly IDossierAdjustmentUnitOfWork _dossierAdjustmentUnitOfWork;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAdjustment"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAdjustmentUnitOfWork">The dossier adjustment unit of work.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        /// <param name="indexer">The indexer.</param>
        public DossierAdjustment(string subSiteCode, IDossierAdjustmentUnitOfWork dossierAdjustmentUnitOfWork, IDossierNoteXmlGenerator dossierNoteXmlGenerator, IIndexer indexer)
        {
            _dossierAdjustmentUnitOfWork = dossierAdjustmentUnitOfWork;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
            _indexer = indexer;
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
            _dossierNoteXmlGenerator.SubSiteCode = subSiteCode;
            _indexer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierNoteXmlGenerator.UiCultureCode = uiCultureCode;
            _indexer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adjusts the dossier access.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string AdjustDossierAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo)
        {
            _dossierAdjustmentUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierAdjustmentUnitOfWork.HomepageDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (dependencyAdjustmentInfo == null)
            {
                return ResponseStatus.Failure;
            }
            if (dependencyAdjustmentInfo.IsNew) //A new employee is created in a company
            {
                _dossierAdjustmentUnitOfWork.SharedDossierRepository.AdjustDossierAccessForNewUser(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.AdjustNewsletterRecipientAccessForNewUser(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
            }
            else
            {
                if (dependencyAdjustmentInfo.IsEditWithMove) //Employee is moved to another company
                {
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.Delete(dependencyAdjustmentInfo.UserId);
                    _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.Delete(dependencyAdjustmentInfo.UserId);
                    _dossierAdjustmentUnitOfWork.HomepageDossierRepository.Delete(dependencyAdjustmentInfo.UserId);
                    //Dossier and newsletter receipient access company base.
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.AdjustDossierAccessMoveToAnotherCompany(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId);
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.AdjustDossierAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                    //Dossier and newsletter receipient access department base.
                    _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.AdjustNewsletterRecipientAccessMoveToAnotherCompany(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId);
                    _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.AdjustNewsletterRecipientAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                }
                else //Employee is moved to another department of the same company
                {
                    _dossierAdjustmentUnitOfWork.HomepageDossierRepository.DeleteByDepartment(dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.OldDepartmentName);
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.DeleteByDepartment(dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.OldDepartmentName);
                    _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.DeleteByDepartment(dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.OldDepartmentName);
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.AdjustDossierAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                    _dossierAdjustmentUnitOfWork.NewsletterRecipientRepository.AdjustNewsletterRecipientAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                }
            }
            return ResponseStatus.Success;
        }


        /// <summary>
        /// Adjusts the dossier ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="removeUserRequest">The remove user request.</param>
        public void AdjustDossierOwnership(int userId, RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest?.DossierIds != null && removeUserRequest.DossierIds.Count > 0 && removeUserRequest.DossierIds.ContainsKey(userId) && removeUserRequest.NewOwnerUserId != 0)
            {
                var dossierIds = removeUserRequest.DossierIds[userId].ToList();
                if (dossierIds.HasItem())
                {
                    var dsFinalDossierNotes = new DataSet { Locale = CultureInfo.InvariantCulture };
                    foreach (long dossierId in dossierIds)
                    {
                        _dossierAdjustmentUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        DataSet dsDossierNotes = _dossierAdjustmentUnitOfWork.DossierRepository.GetDossierNotes(Convert.ToInt32(dossierId), userId);
                        if (dsDossierNotes != null)
                        {
                            dsFinalDossierNotes.Merge(dsDossierNotes);
                        }
                    }
                    _dossierAdjustmentUnitOfWork.DossierRepository.ChangeDossierOwnerOnDelete(userId, removeUserRequest.NewOwnerUserId, dossierIds);
                    _dossierAdjustmentUnitOfWork.SharedDossierRepository.ChangeDossierOwnerOnDelete(removeUserRequest.NewOwnerUserId, dossierIds);
                    _dossierAdjustmentUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _dossierAdjustmentUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotesForAttachNotes(removeUserRequest.NewOwnerUserId, dossierIds, userId, removeUserRequest.CurrentLoggedInUserId);
                    _dossierAdjustmentUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotesForDetachedNotes(removeUserRequest.NewOwnerUserId, dossierIds, userId, removeUserRequest.CurrentLoggedInUserId);
                    if (dsFinalDossierNotes.Tables.Count > 0 && dsFinalDossierNotes.Tables[0].Rows.Count > 0)
                    {
                        var lstDossierbatch = (from DataRow dossierNote in dsFinalDossierNotes.Tables[0].Rows
                                               select new DossierNoteBatch
                                               {
                                                   ActionType = CrabActionType.Update,
                                                   CompanyId = Convert.ToString(removeUserRequest.CompanyId, CultureInfo.InvariantCulture),
                                                   CompanyName = _dossierAdjustmentUnitOfWork.CompanyRepository.GetCompanyNameById(removeUserRequest.CompanyId),
                                                   DocumentId = dossierNote["DocumentID"] != DBNull.Value ? Convert.ToString(dossierNote["DocumentID"], CultureInfo.InvariantCulture) : string.Empty,
                                                   DossierId = Convert.ToString(dossierNote["DossierID"], CultureInfo.InvariantCulture),
                                                   IsPublic = Convert.ToBoolean(dossierNote["IsPublic"], CultureInfo.InvariantCulture),
                                                   NoteText = Convert.ToString(dossierNote["Text"], CultureInfo.InvariantCulture),
                                                   NoteTitle = Convert.ToString(dossierNote["Title"], CultureInfo.InvariantCulture),
                                                   UserId = Convert.ToString(removeUserRequest.NewOwnerUserId, CultureInfo.InvariantCulture),
                                                   UuId = Convert.ToString(dossierNote["Uuid"], CultureInfo.InvariantCulture)
                                               }).ToList();
                        CrabDossierNote(lstDossierbatch);
                    }
                }
            }
        }

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="dossierNoteBatchData">The dossier note batch data.</param>
        private void CrabDossierNote(List<DossierNoteBatch> dossierNoteBatchData)
        {
            if ((dossierNoteBatchData != null) && dossierNoteBatchData.Count > 0)
            {
                var customerName = dossierNoteBatchData[0].CompanyName;
                var userId = dossierNoteBatchData[0].UserId;
                var updateDossierNotes = dossierNoteBatchData.Where(f => f.ActionType.Equals(CrabActionType.Update, StringComparison.OrdinalIgnoreCase)).ToList();
                if ((updateDossierNotes.HasItem()))
                {
                    var dossierNotes = GetDossierNoteCrabData(updateDossierNotes);
                    var dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForUpdateDossierNote(dossierNotes);
                    _indexer.PostData(dossierNoteXml, CrabActionType.Update, customerName, Convert.ToInt32(userId, CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>
        /// Gets the dossier note crab data.
        /// </summary>
        /// <param name="dossierNotes">The dossier notes.</param>
        /// <returns>Returns List of dossier note document</returns>
        private static List<DossierNoteDocument> GetDossierNoteCrabData(List<DossierNoteBatch> dossierNotes)
        {
            List<DossierNoteDocument> dossierNoteCrabData = null;
            if ((dossierNotes.HasItem()))
            {
                dossierNoteCrabData = (from item in dossierNotes
                                       select new DossierNoteDocument
                                       {
                                           Author = item.Author,
                                           DossierId = Convert.ToInt64(item.DossierId, CultureInfo.InvariantCulture),
                                           IsPublic = item.IsPublic,
                                           Link = item.Url,
                                           NoteId = item.NoteId,
                                           PublicationDate = item.PublicationDate,
                                           Text = item.NoteText,
                                           Title = item.NoteTitle,
                                           UserId = Convert.ToInt32(item.UserId, CultureInfo.InvariantCulture)
                                       }).ToList();
            }
            return dossierNoteCrabData;
        }

        /// <summary>
        /// Adjusts the dossier note ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void AdjustDossierNoteOwnership(int userId)
        {
            if (userId > 0)
            {
                _dossierAdjustmentUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userDetails = _dossierAdjustmentUnitOfWork.DossierNoteRepository.GetUserDataByUserId(userId);
                if (userDetails.HasData())
                {
                    foreach (DataRow userDetail in userDetails.Tables[0].Rows)
                    {
                        _dossierAdjustmentUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotes(userDetail.Field<int>("UserID"), userDetail.Field<long>("ID"), userId);
                    }
                }
            }
        }

        #endregion
    }
}
