using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace UbiServices.Records;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#region Login
public record LoginJson(
    [property: JsonPropertyName("platformType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string PlatformType,
    [property: JsonPropertyName("ticket")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Ticket,
    [property: JsonPropertyName("twoFactorAuthenticationTicket")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string TwoFactorAuthenticationTicket,
    [property: JsonPropertyName("profileId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ProfileId,
    [property: JsonPropertyName("userId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string UserId,
    [property: JsonPropertyName("nameOnPlatform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string NameOnPlatform,
    [property: JsonPropertyName("environment")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Environment,
    [property: JsonPropertyName("expiration")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? Expiration,
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("clientIp")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ClientIp,
    [property: JsonPropertyName("clientIpCountry")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ClientIpCountry,
    [property: JsonPropertyName("serverTime")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? ServerTime,
    [property: JsonPropertyName("sessionId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SessionId,
    [property: JsonPropertyName("sessionKey")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SessionKey,
    [property: JsonPropertyName("rememberMeTicket")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string RememberMeTicket,
    [property: JsonPropertyName("rememberDeviceTicket")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string RememberDeviceTicket
);
#endregion
#region UsersMe
public record UsersMe(
    [property: JsonPropertyName("userId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string UserId,
    [property: JsonPropertyName("username")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Username,
    [property: JsonPropertyName("nameOnPlatform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string NameOnPlatform,
    [property: JsonPropertyName("accountIssues")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object AccountIssues,
    [property: JsonPropertyName("communicationOptIn")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? CommunicationOptIn,
    [property: JsonPropertyName("communicationThirdPartyOptIn")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? CommunicationThirdPartyOptIn,
    [property: JsonPropertyName("country")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Country,
    [property: JsonPropertyName("dateCreated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? DateCreated,
    [property: JsonPropertyName("dateAnonymized")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object DateAnonymized,
    [property: JsonPropertyName("dateOfBirth")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? DateOfBirth,
    [property: JsonPropertyName("email")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Email,
    [property: JsonPropertyName("firstName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FirstName,
    [property: JsonPropertyName("gender")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Gender,
    [property: JsonPropertyName("hasAcceptedLegalOptins")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? HasAcceptedLegalOptins,
    [property: JsonPropertyName("lastName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LastName,
    [property: JsonPropertyName("preferredLanguage")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string PreferredLanguage,
    [property: JsonPropertyName("status")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        Status Status,
    [property: JsonPropertyName("phone")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object Phone,
    [property: JsonPropertyName("accountType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string AccountType,
    [property: JsonPropertyName("ageGroup")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string AgeGroup
);

public record Status(
    [property: JsonPropertyName("autoGeneratedUsername")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? AutoGeneratedUsername,
    [property: JsonPropertyName("dateOfBirthApproximated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? DateOfBirthApproximated,
    [property: JsonPropertyName("invalidEmail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? InvalidEmail,
    [property: JsonPropertyName("missingRequiredInformation")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? MissingRequiredInformation,
    [property: JsonPropertyName("pendingDeactivation")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PendingDeactivation,
    [property: JsonPropertyName("targetDeactivationDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object TargetDeactivationDate,
    [property: JsonPropertyName("recoveringPassword")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? RecoveringPassword,
    [property: JsonPropertyName("passwordUpdateRequired")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PasswordUpdateRequired,
    [property: JsonPropertyName("reserved")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Reserved,
    [property: JsonPropertyName("changeEmailPending")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? ChangeEmailPending,
    [property: JsonPropertyName("inactiveAccount")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? InactiveAccount,
    [property: JsonPropertyName("generalStatus")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string GeneralStatus,
    [property: JsonPropertyName("suspiciousActivity")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? SuspiciousActivity,
    [property: JsonPropertyName("locked")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Locked,
    [property: JsonPropertyName("minor")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Minor,
    [property: JsonPropertyName("testAccount")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? TestAccount,
    [property: JsonPropertyName("phoneActivated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PhoneActivated,
    [property: JsonPropertyName("phoneSanctioned")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PhoneSanctioned
);
#endregion
#region ProfilesFriends
public record ProfilesFriends(
    [property: JsonPropertyName("friends")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Friend> Friends
);

public record Friend(
    [property: JsonPropertyName("pid")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Pid,
    [property: JsonPropertyName("state")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string State,
    [property: JsonPropertyName("isFavorite")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? IsFavorite,
    [property: JsonPropertyName("nickname")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Nickname,
    [property: JsonPropertyName("lastModified")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? LastModified,
    [property: JsonPropertyName("friendshipDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? FriendshipDate
);
#endregion
#region VxApplications
public record V1Applications(
    [property: JsonPropertyName("applicationId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ApplicationId,
    [property: JsonPropertyName("name")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Name,
    [property: JsonPropertyName("platform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Platform,
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("overrideResponse")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object OverrideResponse
);

public record AgeRating(
    [property: JsonPropertyName("ratingSystem")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object RatingSystem,
    [property: JsonPropertyName("ratingImage")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object RatingImage,
    [property: JsonPropertyName("descriptors")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<object> Descriptors
);

public record Images(
    [property: JsonPropertyName("lowThumbnail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LowThumbnail,
    [property: JsonPropertyName("highThumbnail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string HighThumbnail,
    [property: JsonPropertyName("background")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Background,
    [property: JsonPropertyName("lowLogo")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LowLogo,
    [property: JsonPropertyName("highLogo")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string HighLogo,
    [property: JsonPropertyName("lowBoxArt")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LowBoxArt,
    [property: JsonPropertyName("highBoxArt")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string HighBoxArt
);

public record V2Applications(
    [property: JsonPropertyName("applicationId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ApplicationId,
    [property: JsonPropertyName("name")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Name,
    [property: JsonPropertyName("platform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Platform,
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("overrideResponse")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object OverrideResponse,
    [property: JsonPropertyName("genre")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object Genre,
    [property: JsonPropertyName("displayName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string DisplayName,
    [property: JsonPropertyName("description")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Description,
    [property: JsonPropertyName("images")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        Images Images,
    [property: JsonPropertyName("ageRating")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        AgeRating AgeRating
);
#endregion
#region V2UserME
public record Profile(
    [property: JsonPropertyName("idOnPlatform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string IdOnPlatform,
    [property: JsonPropertyName("nameOnPlatform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string NameOnPlatform,
    [property: JsonPropertyName("platformType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string PlatformType,
    [property: JsonPropertyName("profileId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ProfileId,
    [property: JsonPropertyName("userId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string UserId
);

public record v2UserMe(
    [property: JsonPropertyName("userId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string UserId,
    [property: JsonPropertyName("username")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Username,
    [property: JsonPropertyName("nameOnPlatform")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object NameOnPlatform,
    [property: JsonPropertyName("accountIssues")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object AccountIssues,
    [property: JsonPropertyName("communicationOptIn")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? CommunicationOptIn,
    [property: JsonPropertyName("communicationThirdPartyOptIn")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? CommunicationThirdPartyOptIn,
    [property: JsonPropertyName("country")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Country,
    [property: JsonPropertyName("dateCreated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? DateCreated,
    [property: JsonPropertyName("dateAnonymized")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object DateAnonymized,
    [property: JsonPropertyName("dateOfBirth")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? DateOfBirth,
    [property: JsonPropertyName("email")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Email,
    [property: JsonPropertyName("firstName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FirstName,
    [property: JsonPropertyName("gender")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Gender,
    [property: JsonPropertyName("hasAcceptedLegalOptins")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? HasAcceptedLegalOptins,
    [property: JsonPropertyName("lastName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LastName,
    [property: JsonPropertyName("preferredLanguage")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string PreferredLanguage,
    [property: JsonPropertyName("status")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        v2Status Status,
    [property: JsonPropertyName("phone")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object Phone,
    [property: JsonPropertyName("profiles")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Profile> Profiles,
    [property: JsonPropertyName("accountType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string AccountType,
    [property: JsonPropertyName("ageGroup")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string AgeGroup
);

public record v2Status(
    [property: JsonPropertyName("autoGeneratedUsername")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? AutoGeneratedUsername,
    [property: JsonPropertyName("dateOfBirthApproximated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? DateOfBirthApproximated,
    [property: JsonPropertyName("invalidEmail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? InvalidEmail,
    [property: JsonPropertyName("missingRequiredInformation")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? MissingRequiredInformation,
    [property: JsonPropertyName("pendingDeactivation")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PendingDeactivation,
    [property: JsonPropertyName("targetDeactivationDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object TargetDeactivationDate,
    [property: JsonPropertyName("recoveringPassword")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? RecoveringPassword,
    [property: JsonPropertyName("passwordUpdateRequired")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PasswordUpdateRequired,
    [property: JsonPropertyName("reserved")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Reserved,
    [property: JsonPropertyName("changeEmailPending")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? ChangeEmailPending,
    [property: JsonPropertyName("inactiveAccount")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? InactiveAccount,
    [property: JsonPropertyName("generalStatus")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string GeneralStatus,
    [property: JsonPropertyName("suspiciousActivity")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? SuspiciousActivity,
    [property: JsonPropertyName("locked")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Locked,
    [property: JsonPropertyName("minor")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? Minor,
    [property: JsonPropertyName("testAccount")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? TestAccount,
    [property: JsonPropertyName("phoneActivated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PhoneActivated,
    [property: JsonPropertyName("phoneSanctioned")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? PhoneSanctioned
);
#endregion
#region catalog
public record AgeRatingGame(
    [property: JsonPropertyName("system")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string System,
    [property: JsonPropertyName("imageUrl")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ImageUrl,
    [property: JsonPropertyName("descriptors")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Descriptor> Descriptors
);

public record Descriptor(
    [property: JsonPropertyName("imageUrl")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object ImageUrl,
    [property: JsonPropertyName("displayName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string DisplayName
);

public record Game(
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("installmentSpaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string InstallmentSpaceId,
    [property: JsonPropertyName("displayName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string DisplayName,
    [property: JsonPropertyName("displayDescription")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string DisplayDescription,
    [property: JsonPropertyName("platforms")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Platform> Platforms,
    [property: JsonPropertyName("siblingGames")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<SiblingGame> SiblingGames,
    [property: JsonPropertyName("installmentDefault")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? InstallmentDefault,
    [property: JsonPropertyName("ageRating")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        AgeRatingGame AgeRating,
    [property: JsonPropertyName("releaseAt")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? ReleaseAt,
    [property: JsonPropertyName("releaseStatusDisplayName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ReleaseStatusDisplayName,
    [property: JsonPropertyName("imageUrls")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        ImageUrls ImageUrls,
    [property: JsonPropertyName("linkUrls")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        LinkUrls LinkUrls
);

public record ImageUrls(
    [property: JsonPropertyName("lowThumbnail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LowThumbnail,
    [property: JsonPropertyName("highThumbnail")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string HighThumbnail,
    [property: JsonPropertyName("background")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Background,
    [property: JsonPropertyName("lowBoxArt")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string LowBoxArt,
    [property: JsonPropertyName("highBoxArt")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string HighBoxArt,
    [property: JsonPropertyName("gameLogoFlat")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string GameLogoFlat,
    [property: JsonPropertyName("gameLogoColor")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string GameLogoColor,
    [property: JsonPropertyName("gameAvatar")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string GameAvatar
);

public record LinkUrls(
    [property: JsonPropertyName("facebook")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Facebook,
    [property: JsonPropertyName("twitter")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Twitter,
    [property: JsonPropertyName("instagram")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Instagram,
    [property: JsonPropertyName("reddit")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Reddit,
    [property: JsonPropertyName("website")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Website
);

public record Platform(
    [property: JsonPropertyName("type")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Type,
    [property: JsonPropertyName("displayName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string DisplayName,
    [property: JsonPropertyName("applicationId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ApplicationId
);

public record CatalogRoot(
    [property: JsonPropertyName("games")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Game> Games
);

public record SiblingGame(
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("platforms")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Platform> Platforms
);
#endregion
#region Requests
public class Request
{
    [JsonInclude]
    [JsonPropertyName("indexName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string IndexName;

    [JsonInclude]
    [JsonPropertyName("params")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Params;
}

public record RequestRoot(
    [property: JsonPropertyName("requests")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<Request> Requests
);
#endregion
#region Spaces
public record V1Spaces(
    [property: JsonPropertyName("spaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceId,
    [property: JsonPropertyName("spaceType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceType,
    [property: JsonPropertyName("spaceName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string SpaceName,
    [property: JsonPropertyName("parentSpaceId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ParentSpaceId,
    [property: JsonPropertyName("parentSpaceName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ParentSpaceName,
    [property: JsonPropertyName("releaseType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ReleaseType,
    [property: JsonPropertyName("platformType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string PlatformType,
    [property: JsonPropertyName("dateCreated")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime DateCreated,
    [property: JsonPropertyName("dateLastModified")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime DateLastModified,
    [property: JsonPropertyName("tags")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object Tags
);
#endregion
#region Betas
public record BetaPhase(
    [property: JsonPropertyName("BetaPhaseId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int BetaPhaseId,
    [property: JsonPropertyName("PhaseType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int PhaseType,
    [property: JsonPropertyName("Name")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Name,
    [property: JsonPropertyName("Tags")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Tags,
    [property: JsonPropertyName("Active")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool Active,
    [property: JsonPropertyName("SystemFields")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<SystemField> SystemFields,
    [property: JsonPropertyName("PlayerGroups")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<PlayerGroup> PlayerGroups,
    [property: JsonPropertyName("WebSiteUrl")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string WebSiteUrl,
    [property: JsonPropertyName("ThumbnailUrl")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string ThumbnailUrl,
    [property: JsonPropertyName("StartDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? StartDate,
    [property: JsonPropertyName("EndDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? EndDate
);

public record PlayerGroup(
    [property: JsonPropertyName("PlayerGroupId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int PlayerGroupId,
    [property: JsonPropertyName("Name")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Name,
    [property: JsonPropertyName("Tags")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Tags,
    [property: JsonPropertyName("PlatformId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int PlatformId,
    [property: JsonPropertyName("DistributionMode")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int DistributionMode,
    [property: JsonPropertyName("AttributionDate")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? AttributionDate
);

public record BetasRoot(
    [property: JsonPropertyName("Code")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Code,
    [property: JsonPropertyName("Name")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Name,
    [property: JsonPropertyName("IntegrationType")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int IntegrationType,
    [property: JsonPropertyName("AllowC2S")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool AllowC2S,
    [property: JsonPropertyName("SystemFields")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<SystemField> SystemFields,
    [property: JsonPropertyName("BetaPhases")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<BetaPhase> BetaPhases,
    [property: JsonPropertyName("Platforms")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<int> Platforms
);

public record SystemField(
    [property: JsonPropertyName("SystemFieldId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int SystemFieldId,
    [property: JsonPropertyName("FieldName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FieldName,
    [property: JsonPropertyName("FieldValue")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FieldValue,
    [property: JsonPropertyName("FieldDefaultValue")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FieldDefaultValue,
    [property: JsonPropertyName("UsedForPlayerRegistration")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool UsedForPlayerRegistration,
    [property: JsonPropertyName("Description")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string Description,
    [property: JsonPropertyName("OrderNumber")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int? OrderNumber,
    [property: JsonPropertyName("IsMandatory")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool IsMandatory
);
#endregion
#region BetasProfile
public record PlayerSystemField(
    [property: JsonPropertyName("FieldName")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FieldName,
    [property: JsonPropertyName("FieldValue")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string FieldValue
);

public record BetasProfileRoot(
    [property: JsonPropertyName("BetaPhaseId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int BetaPhaseId,
    [property: JsonPropertyName("PlayerGroupId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int? PlayerGroupId,
    [property: JsonPropertyName("PlatformId")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        int PlatformId,
    [property: JsonPropertyName("IsApproved")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool IsApproved,
    [property: JsonPropertyName("IsBanned")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool IsBanned,
    [property: JsonPropertyName("DateRegistered")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime DateRegistered,
    [property: JsonPropertyName("DateApprovedAction")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        DateTime? DateApprovedAction,
    [property: JsonPropertyName("AccessCode")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object AccessCode,
    [property: JsonPropertyName("PlayerSourceIds")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<int> PlayerSourceIds,
    [property: JsonPropertyName("CountryCode")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string CountryCode,
    [property: JsonPropertyName("PlayerKey")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        object PlayerKey,
    [property: JsonPropertyName("PlayerSystemFields")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<PlayerSystemField> PlayerSystemFields
);
#endregion

public class RemMe
{
    [JsonInclude]
    [JsonPropertyName("rememberMe")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool RememberMe;

    [JsonInclude]
    [JsonPropertyName("trustedDevice")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public trustedDevice TrustedDevice;

    public class trustedDevice
    {
        [JsonInclude]
        [JsonPropertyName("friendlyName")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string FriendlyName;

        [JsonInclude]
        [JsonPropertyName("id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Id;
    }
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
