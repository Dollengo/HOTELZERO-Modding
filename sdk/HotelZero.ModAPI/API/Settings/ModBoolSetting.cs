namespace HotelZero.Modding
{
    /// <summary>
    /// Boolean checkbox configuration setting for a mod.
    /// Follows the visual and functional behavior of ToggleMod.
    /// </summary>
    public class ModBoolSetting : ModSettingDefinition
    {
        public override ModSettingType Type => ModSettingType.Boolean;

        public bool DefaultValue { get; set; }

        private bool _value;
        public bool Value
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

        public ModBoolSetting() { }

        public ModBoolSetting(string id, string name, bool defaultValue = false, string description = "")
        {
            Id = id;
            Name = name;
            DefaultValue = defaultValue;
            _value = defaultValue;
            Description = description;
        }

        public override object GetBoxedValue() => Value;

        public override void SetBoxedValue(object value)
        {
            if (value is bool b)
            {
                Value = b;
            }
            else if (value is string s && bool.TryParse(s, out bool parsed))
            {
                Value = parsed;
            }
        }

        public override bool Validate(object value, out string errorMessage)
        {
            errorMessage = string.Empty;
            return value is bool || (value is string s && bool.TryParse(s, out _));
        }

        public override void ResetToDefault()
        {
            Value = DefaultValue;
        }
    }
}
