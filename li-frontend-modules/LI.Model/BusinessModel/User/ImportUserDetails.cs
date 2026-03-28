using System;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Import user details.
    /// </summary>
    public class ImportUserDetails
    {
        
        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }
        
        /// <summary>
        /// Gets or sets the is free.
        /// </summary>
        /// <value>
        /// The is free.
        /// </value>
        public string IsFree { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the import user detail status.
        /// </summary>
        /// <value>
        /// The import user detail status.
        /// </value>
        public string ImportUserDetailStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is import valid.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is import valid; otherwise, <c>false</c>.
        /// </value>
        public bool IsImportValid { get; set; }

        /// <summary>
        /// Gets or sets the final start date.
        /// </summary>
        /// <value>
        /// The final start date.
        /// </value>
        public DateTime? FinalStartDate { get; set; }

        /// <summary>
        /// Gets or sets the final end date.
        /// </summary>
        /// <value>
        /// The final end date.
        /// </value>
        public DateTime? FinalEndDate { get; set; }
    }
}