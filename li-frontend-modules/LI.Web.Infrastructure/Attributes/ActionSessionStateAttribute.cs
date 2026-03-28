using System;
using System.Web.SessionState;

namespace LI.Web.Infrastructure.Attributes
{
    /// <summary>
    /// Action session state attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class ActionSessionStateAttribute : Attribute
    {
        /// <summary>
        /// Gets the behavior.
        /// </summary>
        /// <value>
        /// The behavior.
        /// </value>
        public SessionStateBehavior Behavior { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSessionStateAttribute"/> class.
        /// </summary>
        /// <param name="behavior">The behavior.</param>
        public ActionSessionStateAttribute(SessionStateBehavior behavior)
        {
            Behavior = behavior;
        }
    }
}
