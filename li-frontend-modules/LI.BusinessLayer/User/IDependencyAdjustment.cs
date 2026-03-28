using LI.Model.BusinessModel.User;

﻿namespace LI.BusinessLayer.User
 {
     /// <summary>
     /// Dependency adjustment interface for dossier, alert and custom filter.
     /// </summary>
     public interface IDependencyAdjustment : IBusinessBase
     {
        
         #region Methods

         /// <summary>
         /// Adjusts the ownership.
         /// </summary>
         /// <param name="removeUserRequest">The remove user request.</param>
         void AdjustOwnership(RemoveUserRequest removeUserRequest);

         /// <summary>
         /// Adjusts the dossier access.
         /// </summary>
         /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
         /// <returns>Returns response status.</returns>
         string AdjustDossierAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo);

         /// <summary>
         /// Adjusts the alert access.
         /// </summary>
         /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
         /// <returns>Returns response status.</returns>
         string AdjustAlertAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo);

         /// <summary>
         /// Resets the custom filter sharing.
         /// </summary>
         /// <param name="userId">The user identifier.</param>
         /// <param name="companyId">The company identifier.</param>
         /// <returns>Returns response status.</returns>
         string ResetCustomFilterSharing(int userId, int companyId);

         #endregion

     }
 }
