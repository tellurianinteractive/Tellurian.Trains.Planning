namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>The outcome of an upload attempt to the ModuleRegistry.</summary>
/// <param name="Success">Whether the service accepted the plan.</param>
/// <param name="Message">A human-readable result or error message.</param>
public readonly record struct ModuleRegistryUploadResult(bool Success, string Message);
