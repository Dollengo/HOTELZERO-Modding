using System;

namespace HotelZero.Modding
{
    /// <summary>
    /// Numeric configuration setting for a mod with min/max bounds and validation.
    /// Values outside the valid range are clamped or rejected.
    /// </summary>
    public class ModNumericSetting : ModSettingDefinition
    {
        public override ModSettingType Type => ModSettingType.Numeric;

        public double MinValue { get; set; } = 0.0;
        public double MaxValue { get; set; } = 100.0;
        public double Step { get; set; } = 1.0;
        public bool IsInteger { get; set; } = true;
        public double DefaultValue { get; set; } = 0.0;

        private double _value;
        public double Value
        {
            get => _value;
            set
            {
                double clamped = ClampValue(value);
                if (Math.Abs(_value - clamped) > 0.0001)
                {
                    _value = clamped;
                    RaiseValueChanged(_value);
                }
            }
        }

        public ModNumericSetting() { }

        public ModNumericSetting(string id, string name, double defaultValue = 0.0, double minValue = 0.0, double maxValue = 100.0, double step = 1.0, bool isInteger = true, string description = "")
        {
            Id = id;
            Name = name;
            MinValue = minValue;
            MaxValue = maxValue;
            Step = step;
            IsInteger = isInteger;
            DefaultValue = ClampValue(defaultValue);
            _value = DefaultValue;
            Description = description;
        }

        public double ClampValue(double val)
        {
            if (val < MinValue) val = MinValue;
            if (val > MaxValue) val = MaxValue;
            if (IsInteger) val = Math.Round(val);
            return val;
        }

        public double Clamp(double val) => ClampValue(val);

        public override object GetBoxedValue() => Value;

        public override void SetBoxedValue(object value)
        {
            if (value is double d) Value = d;
            else if (value is float f) Value = f;
            else if (value is int i) Value = i;
            else if (value is long l) Value = l;
            else if (value is string s && double.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsed))
            {
                Value = parsed;
            }
        }

        public override bool Validate(object value, out string errorMessage)
        {
            double num;
            if (value is double d) num = d;
            else if (value is float f) num = f;
            else if (value is int i) num = i;
            else if (value is long l) num = l;
            else if (value is string s && double.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsed))
            {
                num = parsed;
            }
            else
            {
                errorMessage = "Invalid numeric format.";
                return false;
            }

            if (num < MinValue || num > MaxValue)
            {
                errorMessage = $"Value must be between {MinValue} and {MaxValue}.";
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
