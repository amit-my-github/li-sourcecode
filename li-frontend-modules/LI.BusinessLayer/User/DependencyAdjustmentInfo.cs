namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Dependency adjustment info class.
    /// </summary>
    public class DependencyAdjustmentInfo
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is new; otherwise, <c>false</c>.
        /// </value>
        public bool IsNew { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit with move.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is edit with move; otherwise, <c>false</c>.
        /// </value>
        public bool IsEditWithMove { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        /// <value>
        /// The name of the department.
        /// </value>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Gets or sets the old name of the department.
        /// </summary>
        /// <value>
        /// The old name of the department.
        /// </value>
        public string OldDepartmentName { get; set; }


        #endregion
    }
}
