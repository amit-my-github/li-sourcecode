using System;
using System.ComponentModel;

namespace LI.Web.Infrastructure.ModelBinder
{
    /// <summary>
    /// Aliased property descriptor class
    /// </summary>
    public sealed class AliasedPropertyDescriptor : PropertyDescriptor
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AliasedPropertyDescriptor"/> class.
        /// </summary>
        /// <param name="alias">The alias.</param>
        /// <param name="descriptor">The descriptor.</param>
        public AliasedPropertyDescriptor(string alias, PropertyDescriptor descriptor)
            : base(alias, null)
        {
            Descriptor = descriptor;
        }

        /// <summary>
        /// Gets the descriptor.
        /// </summary>
        /// <value>
        /// The descriptor.
        /// </value>
        public PropertyDescriptor Descriptor { get; private set; }

        /// <summary>
        /// When overridden in a derived class, returns whether resetting an object changes its value.
        /// </summary>
        /// <param name="component">The component to test for reset capability.</param>
        /// <returns>
        /// true if resetting the component changes its value; otherwise, false.
        /// </returns>
        public override bool CanResetValue(object component)
        {
            return Descriptor.CanResetValue(component);
        }

        /// <summary>
        /// When overridden in a derived class, gets the type of the component this property is bound to.
        /// </summary>
        public override Type ComponentType
        {
            get { return Descriptor.ComponentType; }
        }

        /// <summary>
        /// When overridden in a derived class, gets the current value of the property on a component.
        /// </summary>
        /// <param name="component">The component with the property for which to retrieve the value.</param>
        /// <returns>
        /// The value of a property for a given component.
        /// </returns>
        public override object GetValue(object component)
        {
            return Descriptor.GetValue(component);
        }

        /// <summary>
        /// When overridden in a derived class, gets a value indicating whether this property is read-only.
        /// </summary>
        public override bool IsReadOnly
        {
            get { return Descriptor.IsReadOnly; }
        }

        /// <summary>
        /// When overridden in a derived class, gets the type of the property.
        /// </summary>
        public override Type PropertyType
        {
            get { return Descriptor.PropertyType; }
        }

        /// <summary>
        /// When overridden in a derived class, resets the value for this property of the component to the default value.
        /// </summary>
        /// <param name="component">The component with the property value that is to be reset to the default value.</param>
        public override void ResetValue(object component)
        {
            Descriptor.ResetValue(component);
        }

        /// <summary>
        /// When overridden in a derived class, sets the value of the component to a different value.
        /// </summary>
        /// <param name="component">The component with the property value that is to be set.</param>
        /// <param name="value">The new value.</param>
        public override void SetValue(object component, object value)
        {
            Descriptor.SetValue(component, value);
        }

        /// <summary>
        /// When overridden in a derived class, determines a value indicating whether the value of this property needs to be persisted.
        /// </summary>
        /// <param name="component">The component with the property to be examined for persistence.</param>
        /// <returns>
        /// true if the property should be persisted; otherwise, false.
        /// </returns>
        public override bool ShouldSerializeValue(object component)
        {
            return Descriptor.ShouldSerializeValue(component);
        }
    }
}
