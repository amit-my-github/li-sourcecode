using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Routing;

namespace LI.Web.Infrastructure.Routing
{
    /// <summary>
    /// Class for route constraint
    /// </summary>
    public class RouteConstraint : IRouteConstraint
    {
        #region Member variables & properties

        /// <summary>
        /// Gets or sets the type of the constraint.
        /// </summary>
        /// <value>
        /// The type of the constraint.
        /// </value>
        public RouteConstraintType ConstraintType { get; set; }

        /// <summary>
        /// Gets or sets the constraint values.
        /// </summary>
        /// <value>
        /// The constraint values.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<string> ConstraintValues { get; set; }
        
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RouteConstraint"/> class.
        /// </summary>
        public RouteConstraint() : this(RouteConstraintType.Include, new string[] { }) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="RouteConstraint"/> class.
        /// </summary>
        /// <param name="constraintValues">The constraint values.</param>
        public RouteConstraint(params string[] constraintValues) : this(RouteConstraintType.Include, constraintValues) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="RouteConstraint"/> class.
        /// </summary>
        /// <param name="listType">Type of the list.</param>
        /// <param name="constraintValues">The constraint values.</param>
        public RouteConstraint(RouteConstraintType listType, params string[] constraintValues)
        {
            if (constraintValues == null) throw new ArgumentNullException("constraintValues");

            ConstraintType = listType;
            ConstraintValues = new List<string>(constraintValues);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the URL parameter contains a valid value for this constraint.
        /// </summary>
        /// <param name="httpContext">An object that encapsulates information about the HTTP request.</param>
        /// <param name="route">The object that this constraint belongs to.</param>
        /// <param name="parameterName">The name of the parameter that is being checked.</param>
        /// <param name="values">An object that contains the parameters for the URL.</param>
        /// <param name="routeDirection">An object that indicates whether the constraint check is being performed when an incoming request is being handled or when a URL is being generated.</param>
        /// <returns>
        /// true if the URL parameter contains a valid value; otherwise, false.
        /// </returns>
       public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (string.IsNullOrWhiteSpace(parameterName)) throw new ArgumentNullException("parameterName");
            if (values == null) throw new ArgumentNullException("values");

            var value = values[parameterName.ToLower(CultureInfo.CurrentCulture)] as string;
            bool found = ConstraintValues.Any(s => s.Equals(value, StringComparison.OrdinalIgnoreCase));

            return ConstraintType == RouteConstraintType.Include ? found : !found;
        }

        #endregion

    }
}