// Scripts/Network/Models/ApiModels.cs
using System;
using System.Collections.Generic;

[Serializable]
public class LoginRequest
{
    public string email;
    public string password;
}

[Serializable]
public class RegisterRequest
{
    public string email;
    public string password;
    public string displayName;
}

[Serializable]
public class AuthResponse
{
    public string token;
    public UserDto user;
    public string message;
}

[Serializable]
public class UserDto
{
    public string id;
    public string email;
    public string displayName;
    public string createdAt;       // string Ч JsonUtility плохо работает с DateTime
    public string lastLoginAt;
}

[Serializable]
public class UpdateProfileRequest
{
    public string displayName;
}

[Serializable]
public class ChangePasswordRequest
{
    public string currentPassword;
    public string newPassword;
}

[Serializable]
public class ProgressDto
{
    public double metalAmount;
    public double woodAmount;
    public double essenceAmount;

    public double metalTotalEarned;
    public double woodTotalEarned;
    public double essenceTotalEarned;

    public int metalStage;
    public int woodStage;
    public int essenceStage;

    public double metalBaseProduction;
    public double woodBaseProduction;
    public double essenceBaseProduction;

    public double metalMultiplier;
    public double woodMultiplier;
    public double essenceMultiplier;

    public double metalClickPower;
    public double woodClickPower;
    public double essenceClickPower;

    public float metalCritChance;
    public float woodCritChance;
    public float essenceCritChance;

    public float metalCritMultiplier;
    public float woodCritMultiplier;
    public float essenceCritMultiplier;

    public int metalQuality;
    public int woodQuality;
    public int essenceQuality;

    public double ascensionCurrency;
    public int ascensionCount;

    public long lastUpdatedUnix;

    public List<TechProgressDto> techs = new List<TechProgressDto>();
}

[Serializable]
public class TechProgressDto
{
    public string techId;
    public int level;
}

[Serializable]
public class ApiError
{
    public string message;
    public string[] errors;
}

// ƒл€ простых ответов типа { "message": "..." }
[Serializable]
public class MessageResponse
{
    public string message;
}