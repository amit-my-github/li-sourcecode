using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LI.Web.Core.Annotations
{
    /// <summary>
    /// File types attribute class
    /// </summary>
    /// <seealso cref="ValidationAttribute" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class FileTypesAttribute : ValidationAttribute
    {
        #region Member variables

        /// <summary>
        /// The types
        /// </summary>
        private readonly List<string> _types;

        /// <summary>
        /// The resource key
        /// </summary>
        private readonly string _resourceKey;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FileTypesAttribute" /> class.
        /// </summary>
        /// <param name="types">The types.</param>
        /// <param name="resourceKey">The resource key.</param>
        public FileTypesAttribute(string types, string resourceKey)
        {
            if (types != null)
            {
                _types = types.Split(',').ToList();
            }
            _resourceKey = resourceKey;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the types.
        /// </summary>
        /// <value>
        /// The types.
        /// </value>
        public ICollection<string> Types
        {
            get { return _types; }
        }

        /// <summary>
        /// Gets the resource key.
        /// </summary>
        /// <value>
        /// The resource key.
        /// </value>
        public string ResourceKey
        {
            get { return _resourceKey; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns true if file type is valid.
        /// </summary>
        /// <param name="value">The value of the object to validate.</param>
        /// <returns>
        /// true if the specified value is valid; otherwise, false.
        /// </returns>
        public override bool IsValid(object value)
        {
            var postedFile = value as HttpPostedFileBase;
            if (postedFile?.FileName == null) return true;
            var fileExt = System.IO.Path.GetExtension(postedFile.FileName).Substring(1);
            return _types != null && _types.Contains(fileExt, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Applies formatting to an error message, based on the data field where the error occurred.
        /// </summary>
        /// <param name="name">The name to include in the formatted message.</param>
        /// <returns>
        /// An instance of the formatted error message.
        /// </returns>
        public override string FormatErrorMessage(string name)
        {
            return TextResources.GetResource(_resourceKey);
        }

        #endregion
    }
}