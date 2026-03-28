using LI.Model.BusinessModel.User;

﻿namespace LI.BusinessLayer.User
 {
     /// <summary>
     /// Interface for dossier adjustment.
     /// </summary>
     public interface IDossierAdjustment : IBusinessBase
     {
         
         #region Methods

         /// <summary>
         /// Adjusts the dossier ownership.
         /// </summary>
         /// <param name="userId">The user identifier.</param>
         /// <param name="removeUserRequest">The remove user request.</param>
         void AdjustDossierOwnership(int userId, RemoveUserRequest removeUserRequest);

         /// <summary>
         /// Adjusts the dossier access.
         /// </summary>
         /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
         /// <returns>Returns response status.</returns>
         string AdjustDossierAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo);

        /// <summary>
        /// Adjusts the dossier note ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void AdjustDossierNoteOwnership(int userId);

         #endregion
     }
 }
