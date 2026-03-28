using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using System;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// University user affiliation helper class
    /// </summary>
    public static class UniversityUserAffiliationHelper
    {
        #region Methods

        /// <summary>
        /// Gets the type of the university user.
        /// </summary>
        /// <param name="affiliationType">Type of the affiliation.</param>
        /// <param name="universityEmployeeType">Type of the university employee.</param>
        /// <returns>
        /// Returns the type of the university user
        /// </returns>
        public static string GetUniversityUserType(string affiliationType, string universityEmployeeType)
        {
            var universityUserType = OpenAccessType.Student;
            if (string.Equals(affiliationType, UniversityAffiliationType.Employee, StringComparison.OrdinalIgnoreCase))
            {
                universityUserType = !string.IsNullOrWhiteSpace(universityEmployeeType) && string.Equals(universityEmployeeType, UniversityEmployeeType.Teacher, StringComparison.OrdinalIgnoreCase) ? OpenAccessType.Teacher : OpenAccessType.Employee;
            }
            return universityUserType;
        }

        #endregion
    }
}