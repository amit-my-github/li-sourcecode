using System.Collections.Generic;

namespace LI.BusinessLayer.User.Data
{
    /// <summary>
    /// Move to alumni company other information class
    /// </summary>
    public class MoveToAlumniCompanyOtherInformation
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveToAlumniCompanyOtherInformation"/> class.
        /// </summary>
        public MoveToAlumniCompanyOtherInformation()
        {
            Fields = new List<FieldData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<FieldData> Fields { get; private set; }

        #endregion
    }
}
