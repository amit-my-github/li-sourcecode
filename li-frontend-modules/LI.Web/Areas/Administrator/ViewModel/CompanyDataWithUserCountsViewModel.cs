using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company data with user counts view model class
    /// </summary>
    public class CompanyDataWithUserCountsViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyDataWithUserCountsViewModel"/> class.
        /// </summary>
        public CompanyDataWithUserCountsViewModel()
        {
            FilterOptions = new Dictionary<string, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the maximum users.
        /// </summary>
        /// <value>
        /// The maximum users.
        /// </value>
        public int MaxUsers { get; set; }

        /// <summary>
        /// Gets or sets the active users.
        /// </summary>
        /// <value>
        /// The active users.
        /// </value>
        public int ActiveUsers { get; set; }

        /// <summary>
        /// Gets or sets the loggedin users.
        /// </summary>
        /// <value>
        /// The loggedin users.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Loggedin")]
        public int LoggedinUsers { get; set; }

        /// <summary>
        /// Gets or sets the blocked users.
        /// </summary>
        /// <value>
        /// The blocked users.
        /// </value>
        public int BlockedUsers { get; set; }

        /// <summary>
        /// Gets or sets the company administrators.
        /// </summary>
        /// <value>
        /// The company administrators.
        /// </value>
        public int CompanyAdministrators { get; set; }

        /// <summary>
        /// Gets or sets the expired users.
        /// </summary>
        /// <value>
        /// The expired users.
        /// </value>
        public int ExpiredUsers { get; set; }

        /// <summary>
        /// Gets or sets the not active users.
        /// </summary>
        /// <value>
        /// The not active users.
        /// </value>
        public int NotActiveUsers { get; set; }

        /// <summary>
        /// Gets or sets the deactivated users.
        /// </summary>
        /// <value>
        /// The deactivated users.
        /// </value>
        public int DeactivatedUsers { get; set; }

        /// <summary>
        /// Gets or sets the application not yet used.
        /// </summary>
        /// <value>
        /// The application not yet used.
        /// </value>
        public int ApplicationNotYetUsed { get; set; }

        /// <summary>
        /// Gets or sets the application not used for long time.
        /// </summary>
        /// <value>
        /// The application not used for long time.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "long")]
        public int ApplicationNotUsedForLongTime { get; set; }

        /// <summary>
        /// Gets or sets the unconfirmed users.
        /// </summary>
        /// <value>
        /// The unconfirmed users.
        /// </value>
        public int UnconfirmedUsers { get; set; }

        /// <summary>
        /// Gets or sets the filter options.
        /// </summary>
        /// <value>
        /// The filter options.
        /// </value>
        public Dictionary<string, string> FilterOptions { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow user import.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow user import; otherwise, <c>false</c>.
        /// </value>
        public bool AllowUserImport { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether user creation is allowed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if user creation is allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowUserCreation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether move operation is allowed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if move operation is allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowMoveOperation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAdmin { get; set; }
        
        /// <summary>
        /// Gets or sets the deleted users.
        /// </summary>
        /// <value>
        /// The deleted users.
        /// </value>
        public int DeletedUsers { get; set; }
                
        /// <summary>
        /// Gets or sets the university students.
        /// </summary>
        /// <value>
        /// The university students.
        /// </value>
        public int UniversityStudents { get; set; }

        /// <summary>
        /// Gets or sets the university employees.
        /// </summary>
        /// <value>
        /// The university employees.
        /// </value>
        public int UniversityEmployees { get; set; }

        /// <summary>
        /// Gets or sets the university teachers.
        /// </summary>
        /// <value>
        /// The university teachers.
        /// </value>
        public int UniversityTeachers { get; set; }

        #endregion
    }
}
