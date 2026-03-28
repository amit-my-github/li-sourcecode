using LI.Web.Core.Resources;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace LI.Web.Core.Annotations
{
    /// <summary>
    /// File size attribute class
    /// </summary>
    /// <seealso cref="ValidationAttribute" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class FileSizeAttribute : ValidationAttribute
    {
        #region Member variables

        /// <summary>
        /// The maximum size
        /// </summary>
        private readonly int _maxSize;

        /// <summary>
        /// The resource key
        /// </summary>
        private readonly string _resourceKey;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FileSizeAttribute"/> class.
        /// </summary>
        /// <param name="maxSize">The maximum size in bytes.</param>
        /// <param name="resourceKey">The resource key.</param>
        public FileSizeAttribute(int maxSize, string resourceKey)
        {
            _maxSize = maxSize;
            _resourceKey = resourceKey;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the maximum size.
        /// </summary>
        /// <value>
        /// The maximum size.
        /// </value>
        public int MaxSize
        {
            get { return _maxSize; }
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
        /// Returns true if size is valid.
        /// </summary>
        /// <param name="value">The value of the object to validate.</param>
        /// <returns>
        /// true if the specified value is valid; otherwise, false.
        /// </returns>
        public override bool IsValid(object value)
        {
            return !(value is HttpPostedFileBase postedFile) || postedFile.ContentLength <= _maxSize;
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