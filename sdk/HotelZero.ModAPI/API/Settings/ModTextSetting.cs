using System;
using System.Text.RegularExpressions;

namespace HotelZero.Modding
{
    /// <summary>
    /// Compact LineEdit text setting for a mod with customizable input constraints.
    /// Supports char limits, placeholder, alphanumeric/letters/numbers/custom regex rules.
    /// </summary>
    public class ModTextSetting : ModSettingDefinition
    {
        public override ModSettingType Type => ModSettingType.Text;

        public string DefaultValue { get; set; } = string.Empty;
        public string Placeholder { get; set; } = string.Empty;
        public int MaxLength { get; set; } = 64;
        public TextConstraintType Constraint { get; set; } = TextConstraintType.Any;
        public TextConstraintType ConstraintType { get => Constraint; set => Constraint = value; }
        public string AllowedCharacters { get; set; } = string.Empty;
        public string RegexPattern { get; set; } = string.Empty;

        private string _value = string.Empty;
        public string Value
        {
            get => _value;
            set
            {
                string sanitized = Sanitize(value);
                if (_value != sanitized)
                {
                    _value = sanitized;
                    RaiseValueChanged(_value);
                }
            }
        }

        public ModTextSetting() { }

        public ModTextSetting(string id, string name, string defaultValue = "", string description = "", string placeholder = "", int maxLength = 64)
        {
            Id = id;
            Name = name;
            DefaultValue = defaultValue ?? string.Empty;
            _value = DefaultValue;
            Description = description;
            Placeholder = placeholder;
            MaxLength = maxLength;
        }

        public override object GetBoxedValue() => Value;

        public override void SetBoxedValue(object value)
        {
            Value = value?.ToString() ?? string.Empty;
        }

        public override bool Validate(object value, out string errorMessage)
        {
            string str = value?.ToString() ?? string.Empty;
            if (MaxLength > 0 && str.Length > MaxLength)
            {
                errorMessage = $"Length exceeds maximum allowed of {MaxLength} characters.";
                return false;
            }

            switch (Constraint)
            {
                case TextConstraintType.LettersOnly:
                    foreach (char c in str)
                    {
                        if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                        {
                            errorMessage = "Only letters and spaces are allowed.";
                            return false;
                        }
                    }
                    break;

                case TextConstraintType.NumbersOnly:
                    foreach (char c in str)
                    {
                        if (!char.IsDigit(c))
                        {
                            errorMessage = "Only digits are allowed.";
                            return false;
                        }
                    }
                    break;

                case TextConstraintType.Alphanumeric:
                    foreach (char c in str)
                    {
                        if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                        {
                            errorMessage = "Only letters, numbers, and spaces are allowed.";
                            return false;
                        }
                    }
                    break;

                case TextConstraintType.CustomCharacters:
                    if (!string.IsNullOrEmpty(AllowedCharacters))
                    {
                        foreach (char c in str)
                        {
                            if (!AllowedCharacters.Contains(c))
                            {
                                errorMessage = $"Character '{c}' is not permitted.";
                                return false;
                            }
                        }
                    }
                    break;

                case TextConstraintType.CustomRegex:
                    if (!string.IsNullOrEmpty(RegexPattern))
                    {
                        if (!Regex.IsMatch(str, RegexPattern))
                        {
                            errorMessage = "Input does not match the required pattern.";
                            return false;
                        }
                    }
                    break;
            }

            errorMessage = string.Empty;
            return true;
        }

        public string FilterInput(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var sb = new System.Text.StringBuilder();
            foreach (char c in input)
            {
                bool allowed = Constraint switch
                {
                    TextConstraintType.LettersOnly => char.IsLetter(c) || char.IsWhiteSpace(c),
                    TextConstraintType.NumbersOnly => char.IsDigit(c),
                    TextConstraintType.Alphanumeric => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c),
                    TextConstraintType.CustomCharacters => string.IsNullOrEmpty(AllowedCharacters) || AllowedCharacters.Contains(c),
                    _ => true
                };
                if (allowed) sb.Append(c);
            }
            string res = sb.ToString();
            if (MaxLength > 0 && res.Length > MaxLength)
            {
                res = res.Substring(0, MaxLength);
            }
            return res;
        }

        public string Sanitize(string input)
        {
            if (input == null) return string.Empty;
            return FilterInput(input);
        }

        public override void ResetToDefault()
        {
            Value = DefaultValue;
        }
    }
}
