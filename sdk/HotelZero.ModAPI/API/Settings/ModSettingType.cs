namespace HotelZero.Modding
{
    /// <summary>
    /// Supported user configuration control types for individual mods.
    /// Easily extensible for new control types without breaking existing mods.
    /// </summary>
    public enum ModSettingType
    {
        Boolean,
        Text,
        Numeric,
        Choice
    }

    /// <summary>
    /// Input validation and character restriction types for text settings.
    /// </summary>
    public enum TextConstraintType
    {
        Any,
        LettersOnly,
        NumbersOnly,
        Alphanumeric,
        CustomCharacters,
        CustomRegex
    }
}
