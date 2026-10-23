using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    public enum ModCommandParameterType
    {
        String,
        Integer,
        Float,
        Boolean,
        PlayerName,
        Choice,
        FreeText
    }

    /// <summary>
    /// Context passed to parameter autocomplete providers.
    /// Provides the current command, parameter being edited, previous arguments (for contextual suggestions),
    /// and the local player instance.
    /// </summary>
    public class CommandAutocompleteContext
    {
        public string CommandName { get; set; } = string.Empty;
        public int ParameterIndex { get; set; }
        public string ParameterName { get; set; } = string.Empty;
        public IReadOnlyList<string> PreviousArguments { get; set; } = Array.Empty<string>();
        public string PartialCurrentInput { get; set; } = string.Empty;
        public CharacterBody3D LocalPlayer { get; set; }
    }

    /// <summary>
    /// Provider interface for dynamic, contextual parameter autocomplete suggestions.
    /// </summary>
    public interface IParameterAutocompleteProvider
    {
        IEnumerable<string> GetSuggestions(CommandAutocompleteContext context);
    }

    /// <summary>
    /// Default choice provider for enum/fixed string parameter options.
    /// </summary>
    public class ChoiceAutocompleteProvider : IParameterAutocompleteProvider
    {
        private readonly string[] _choices;

        public ChoiceAutocompleteProvider(params string[] choices)
        {
            _choices = choices ?? Array.Empty<string>();
        }

        public IEnumerable<string> GetSuggestions(CommandAutocompleteContext context)
        {
            string partial = context.PartialCurrentInput?.ToLowerInvariant() ?? string.Empty;
            foreach (var choice in _choices)
            {
                if (string.IsNullOrEmpty(partial) || choice.ToLowerInvariant().StartsWith(partial))
                {
                    yield return choice;
                }
            }
        }
    }

    /// <summary>
    /// Parameter definition for a registered mod command.
    /// </summary>
    public class ModCommandParameter
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ModCommandParameterType Type { get; set; } = ModCommandParameterType.String;
        public bool IsOptional { get; set; } = false;
        public string DefaultValue { get; set; } = string.Empty;
        public List<string> Choices { get; set; } = new();
        public IParameterAutocompleteProvider AutocompleteProvider { get; set; }

        public ModCommandParameter() { }

        public ModCommandParameter(string name, ModCommandParameterType type = ModCommandParameterType.String, bool isOptional = false, string description = "")
        {
            Name = name;
            Type = type;
            IsOptional = isOptional;
            Description = description;
        }
    }

    /// <summary>
    /// Execution context passed to a command handler in C#.
    /// </summary>
    public class CommandExecutionContext
    {
        public CharacterBody3D Sender { get; set; }
        public string SenderName { get; set; } = "Player";
        public string RawCommandText { get; set; } = string.Empty;
        public string CommandName { get; set; } = string.Empty;
        public IReadOnlyList<string> Arguments { get; set; } = Array.Empty<string>();
        public bool IsServerAuthority { get; set; } = true;

        public Action<string> ReplyCallback { get; set; }

        public void Reply(string message)
        {
            ReplyCallback?.Invoke(message);
        }
    }

    /// <summary>
    /// Result returned by command execution.
    /// </summary>
    public class CommandResult
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;

        public static CommandResult Ok(string message = "") => new() { Success = true, Message = message };
        public static CommandResult Error(string message) => new() { Success = false, Message = message };
    }

    /// <summary>
    /// Complete definition of a C# mod command registered via the public API.
    /// </summary>
    public class ModCommand
    {
        public string Name { get; set; } = string.Empty;
        public List<string> Aliases { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Mods";
        public string ModId { get; set; } = string.Empty;

        public bool RequiresServerAuthority { get; set; } = false;
        public bool DisablesAchievements { get; set; } = false;
        public string DisqualificationReason { get; set; } = string.Empty;

        public List<ModCommandParameter> Parameters { get; set; } = new();
        public Func<CommandExecutionContext, CommandResult> Handler { get; set; }

        /// <summary>
        /// Builds the usage hint string (e.g. "/stamina <mode> [player] [duration]").
        /// </summary>
        public string GetUsageHint()
        {
            string cleanName = (Name ?? string.Empty).TrimStart('/', '-');
            string prefix = "/" + cleanName;
            var parts = new List<string> { prefix };
            foreach (var p in Parameters)
            {
                parts.Add(p.IsOptional ? $"[{p.Name}]" : $"<{p.Name}>");
            }
            if (!string.IsNullOrWhiteSpace(Description))
            {
                return $"{string.Join(" ", parts)} - {Description}";
            }
            return string.Join(" ", parts);
        }
    }

    /// <summary>
    /// Public service interface for registering, querying, and executing mod commands.
    /// </summary>
    public interface IModCommandService
    {
        void RegisterCommand(ModCommand command);
        void UnregisterCommand(string commandName);
        void UnregisterAllForMod(string modId);
        bool HasCommand(string commandName);
        ModCommand GetCommand(string commandName);
        IEnumerable<ModCommand> GetAllCommands();
        IEnumerable<string> GetCommandSuggestions(string partialCommand);
        IEnumerable<string> GetCommandSuggestions(string partialCommand, bool isServerAuthority);
        IEnumerable<string> GetParameterSuggestions(string commandName, int paramIndex, IReadOnlyList<string> previousArgs, string partialInput, CharacterBody3D localPlayer);
        IEnumerable<string> GetParameterSuggestions(string fullInput, int caretPosition, bool isServerAuthority = true);
        CommandResult Execute(string rawInput, CharacterBody3D sender = null, Action<string> replyCallback = null);
    }
}
