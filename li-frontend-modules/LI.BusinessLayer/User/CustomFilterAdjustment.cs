using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Custom filter adjustment class.
    /// </summary>
    public class CustomFilterAdjustment : BusinessBase, ICustomFilterAdjustment
    {

        #region Member variables

        /// <summary>
        /// The reset preselection profile sharing unit of work
        /// </summary>
        private readonly ICustomFilterAdjustmentUnitOfWork _customFilterAdjustmentUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterAdjustment"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterAdjustmentUnitOfWork">The custom filter adjustment unit of work.</param>
        public CustomFilterAdjustment(string subSiteCode, ICustomFilterAdjustmentUnitOfWork customFilterAdjustmentUnitOfWork)
        {
            _customFilterAdjustmentUnitOfWork = customFilterAdjustmentUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adjusts the custom filter ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="removeUserRequest">The remove user request.</param>
        public void AdjustCustomFilterOwnership(int userId, RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest == null)
            {
                return;
            }
            if (removeUserRequest.ShareProfileIds != null && removeUserRequest.ShareProfileIds.Count > 0 && removeUserRequest.ShareProfileIds.ContainsKey(userId) && removeUserRequest.NewOwnerUserId != 0)
            {
                var preselectionProfileListIdList = removeUserRequest.ShareProfileIds[userId].ToList();
                if (preselectionProfileListIdList.HasItem())
                {
                    _customFilterAdjustmentUnitOfWork.PreSelectionProfilesRepository.ChangeAlertOwnerOnDelete(userId, removeUserRequest.NewOwnerUserId, preselectionProfileListIdList);
                    _customFilterAdjustmentUnitOfWork.SharePreSelectionProfilesRepository.ChangeAlertOwnerOnDelete(removeUserRequest.NewOwnerUserId, preselectionProfileListIdList);
                }
            }
        }

        /// <summary>
        /// Resets the custom filter sharing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string ResetCustomFilterSharing(int userId, int companyId)
        {
            //Reset used profile in alert
            _customFilterAdjustmentUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            DataSet alerts = _customFilterAdjustmentUnitOfWork.AlertRepository.GetUsedProfileData(userId, companyId);
            UpdateAlertData(alerts, companyId);

            //Delete individually shared profiles, created by this user
            _customFilterAdjustmentUnitOfWork.SharePreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _customFilterAdjustmentUnitOfWork.SharePreSelectionProfilesRepository.Delete(userId);

            //Delete dept shared profiles, created by this user
            _customFilterAdjustmentUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _customFilterAdjustmentUnitOfWork.SharePreSelectionProfileDepartmentRepository.Delete(userId);

            //Make profile of this user private
            _customFilterAdjustmentUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _customFilterAdjustmentUnitOfWork.PreSelectionProfilesRepository.Update(userId);

            return ResponseStatus.Success;
        }

        /// <summary>
        /// Updates the alert data.
        /// </summary>
        /// <param name="alerts">The alerts.</param>
        /// <param name="companyId">The company identifier.</param>
        private void UpdateAlertData(DataSet alerts, int companyId)
        {
            if ((alerts != null) && alerts.Tables.Count > 0 && alerts.Tables[0].Rows.Count > 0)
            {
                var pastDataHistory = new Dictionary<int, string>();
                var pastExtHistory = new Dictionary<int, bool>();
                foreach (DataRow dr in alerts.Tables[0].Rows)
                {
                    var isExternal = false;
                    if (companyId != Convert.ToInt32(dr["CompID"], CultureInfo.InvariantCulture))
                    {
                        isExternal = true;
                    }
                    else if (dr["IsExternalPreSelectionProfileUsed"] != DBNull.Value && Convert.ToBoolean(dr["IsExternalPreSelectionProfileUsed"], CultureInfo.InvariantCulture))
                    {
                        isExternal = true;
                    }
                    else if (pastExtHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)))
                    {
                        isExternal = true;
                    }
                    var preselectionProfileData = PastPreSelectionProfileDataXml.Generate(dr["ProfileData"].ToString(), dr["TextFilterData"].ToString());
                    var updatedPastPreselProfData = dr["PastPreselectionProfileData"].ToString();
                    if (pastDataHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)))
                    {
                        updatedPastPreselProfData = pastDataHistory[Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)];
                    }
                    if (!string.IsNullOrWhiteSpace(preselectionProfileData))
                    {
                        if (!string.IsNullOrWhiteSpace(updatedPastPreselProfData))
                        {
                            updatedPastPreselProfData = updatedPastPreselProfData.Insert(updatedPastPreselProfData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preselectionProfileData);
                        }
                        else
                        {
                            updatedPastPreselProfData = "<PastProfiles>" + preselectionProfileData + "</PastProfiles>";
                        }
                    }
                    _customFilterAdjustmentUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _customFilterAdjustmentUnitOfWork.AlertRepository.UpdateAlertData(updatedPastPreselProfData, isExternal, Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture));
                    _customFilterAdjustmentUnitOfWork.AlertRepository.DeleteAlertPreSelectionProfileMapping(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture), Convert.ToInt32(dr["PreselectionProfileID"], CultureInfo.InvariantCulture));

                    if (pastDataHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)))
                    {
                        pastDataHistory[Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)] = updatedPastPreselProfData;
                    }
                    else
                    {
                        pastDataHistory.Add(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture), updatedPastPreselProfData);
                    }
                    if (isExternal && !pastExtHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)))
                    {
                        pastExtHistory.Add(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture), true);
                    }
                }
            }
        }

        #endregion

    }

}
