using System;
using System.Collections.Generic;

namespace VPet.Plugin.GoldenBoost;

/// <summary>Base exception for expected pipeline failures that end in an error result.</summary>
public class ResponseException : Exception
{
    public ErrorCode Code { get; }

    public IReadOnlyDictionary<string, object?> Response { get; }

    public ResponseException(string message, ErrorCode code, IReadOnlyDictionary<string, object?>? response = null)
        : base(message)
    {
        Code = code;
        Response = response ?? new Dictionary<string, object?>();
    }
}

public sealed class SettingsValidationException(string message, IReadOnlyDictionary<string, object?>? response = null)
    : ResponseException(message, ErrorCode.ValidationFailed, response);

public sealed class ClaimInProgressException(string message)
    : ResponseException(message, ErrorCode.ClaimInProgress);

public sealed class CooldownActiveException(string message, IReadOnlyDictionary<string, object?> response)
    : ResponseException(message, ErrorCode.CooldownActive, response);

public sealed class DailyLimitReachedException(string message, IReadOnlyDictionary<string, object?> response)
    : ResponseException(message, ErrorCode.DailyLimitReached, response);

public sealed class ConfirmationRequiredException(string message)
    : ResponseException(message, ErrorCode.ConfirmationRequired);

public sealed class InvalidPetStateException(string message, IReadOnlyDictionary<string, object?> response)
    : ResponseException(message, ErrorCode.InvalidPetState, response);

public sealed class RewardLimitReachedException(string message, IReadOnlyDictionary<string, object?> response)
    : ResponseException(message, ErrorCode.RewardLimitReached, response);
