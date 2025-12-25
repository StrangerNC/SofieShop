namespace Application.DTOs;

public record RegisterUserRequest(
    string FullName,
    string PhoneNumber,
    string Password
);

public record LoginUserRequest(
    string PhoneNumber,
    string Password
);

public record AuthResponse(
    Guid UserId,
    string FullName,
    string AccessToken,
    string RefreshToken
);