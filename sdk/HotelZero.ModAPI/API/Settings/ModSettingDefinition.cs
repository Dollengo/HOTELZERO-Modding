using System;

namespace HotelZero.Modding
{
    /// <summary>
    /// Base class for all mod settings definitions.
    /// Provides metadata, validation, default value management, and value change events.
    /// </summary>
    public abstract class ModSettingDefinition
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get => string.IsNullOrEmpty(Name) ? Id : Name; set => Name = value; }
        public string Description { get; set; } = string.Empty;
        public abstract ModSettingType Type { get; }

        public event Action<object> OnValueChanged;

        public abstract object GetBoxedValue();
        public abstract void SetBoxedValue(object value);
        public abstract bool Validate(object value, out string errorMessage);
        public abstract void ResetToDefault();

        protected void RaiseValueChanged(object newValue)
        {
            OnValueChanged?.Invoke(newValue);
        }
    }
}
