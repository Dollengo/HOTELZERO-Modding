using System;
using System.Collections.Generic;

namespace HotelZero.Modding
{
    /// <summary>
    /// Dropdown / option selector setting for future extensibility.
    /// </summary>
    public class ModChoiceSetting : ModSettingDefinition
    {
        public override ModSettingType Type => ModSettingType.Choice;

        public List<string> Choices { get; set; } = new();
        public List<string> ChoiceLabels { get; set; } = new();
        public string DefaultValue { get; set; } = string.Empty;

        private string _value = string.Empty;
        public string Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    RaiseValueChanged(_value);
                }
            }
        }

        public ModChoiceSetting() { }

        public ModChoiceSetting(string id, string name, IEnumerable<string> choices, string defaultValue = "", string description = "")
        {
            Id = id;
            Name = name;
            Choices = new List<string>(choices ?? Array.Empty<string>());
            DefaultValue = defaultValue ?? (Choices.Count > 0 ? Choices[0] : string.Empty);
            _value = DefaultValue;
            Description = description;
        }

        public override object GetBoxedValue() => Value;

        public override void SetBoxedValue(object value)
        {
            Value = value?.ToString() ?? string.Empty;
        }

        public override bool Validate(object value, out string errorMessage)
        {
            string s = value?.ToString() ?? string.Empty;
            if (Choices.Count > 0 && !Choices.Contains(s))
            {
                errorMessage = $"Value '{s}' is not a valid choice.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        public override void ResetToDefault()
        {
            Value = DefaultValue;
        }
    }
}
