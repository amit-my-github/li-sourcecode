using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Http.Description;

namespace LI.WebApi.Core.Filters
{
    /// <summary>
    /// Swagger complex type operation filter class
    /// </summary>
    /// <seealso cref="IOperationFilter" />
    public class SwaggerComplexTypeOperationFilter : IOperationFilter
    {
        #region Methods

        /// <summary>
        /// Applies the specified operation.
        /// </summary>
        /// <param name="operation">The operation.</param>
        /// <param name="schemaRegistry">The schema registry.</param>
        /// <param name="apiDescription">The API description.</param>
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            if (operation != null)
            {
                if (operation.parameters != null && apiDescription != null)
                {
                    var complexParameters = operation.parameters.Where(x => x.@in == "query" && !string.IsNullOrWhiteSpace(x.name)).ToArray();
                    foreach (var parameter in complexParameters)
                    {
                        if (!parameter.name.Contains('.')) continue;
                        parameter.name = parameter.name.Split('.')[1];
                    }

                    var parameters = apiDescription.ActionDescriptor.GetParameters();
                    foreach (var parameter in parameters)
                    {
                        foreach (var property in parameter.ParameterType.GetProperties())
                        {
                            var param = operation.parameters.FirstOrDefault(o => o.name.ToUpperInvariant().Contains(property.Name.ToUpperInvariant()));
                            if (param == null) continue;
                            var name = GetNameFromAttribute(property);
                            if (!string.IsNullOrEmpty(name))
                            {
                                param.name = GetNameFromAttribute(property);
                            }
                        }
                    }
                }

                //Add outh requirement
                if (operation.security == null)
                {
                    operation.security = new List<IDictionary<string, IEnumerable<string>>>();
                }

                var oAuthRequirements = new Dictionary<string, IEnumerable<string>>
                {
                    {"oauth2", Enumerable.Empty<string>()}
                };
                operation.security.Add(oAuthRequirements);

                //Add header
                if (operation.parameters == null)
                {
                    operation.parameters = new List<Parameter>();
                }
                operation.parameters.Insert(0, new Parameter
                {
                    @in = "header",
                    name = "X-SubSiteCode",
                    required = false,
                    description = "Subsite code. Default value: LI",
                    @default = "LI",
                    type = "string"
                });
            }
        }

        /// <summary>
        /// Gets the name from attribute.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        private static string GetNameFromAttribute(PropertyInfo property)
        {
            var customAttributes = property.GetCustomAttributes(typeof(DataMemberAttribute), true);
            if (customAttributes.Length > 0)
            {
                var attribute = customAttributes[0] as DataMemberAttribute;
                if (attribute != null) return attribute.Name;
            }
            return string.Empty;
        }

        #endregion
    }
}