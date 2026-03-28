using System;

namespace LI.Web.Infrastructure.Attributes
{
    /// <summary>
    /// Allows you to create aliases that can be used for model properties at
    /// model binding time (i.e. when data comes from a request).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public sealed class BindAliasAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BindAliasAttribute"/> class.
        /// </summary>
        /// <param name="alias">The alias.</param>
        public BindAliasAttribute(string alias)
        {
            Alias = alias;
        }

        /// <summary>
        /// Gets the alias.
        /// </summary>
        /// <value>
        /// The alias.
        /// </value>
        public string Alias { get; private set; }

        /// <summary>
        /// When implemented in a derived class, gets a unique identifier for this <see cref="T:System.Attribute" />.
        /// </summary>
        public override object TypeId
        {
            get { return Alias; }
        }
    }
}
