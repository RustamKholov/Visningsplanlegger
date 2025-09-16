namespace ViewingPlanner.Common.DTOs;

public record PropertyDto(
    int Id,
    string Title,
    string Address,
    string AgentName,
    string? Notes,
    DateTime CreatedAt
);

public record CreatePropertyDto(
    string Title,
    string Address,
    string AgentName,
    string? Notes
);

public record ViewingDto(
    int Id,
    int PropertyId,
    string PropertyTitle,
    string PropertyAddress,
    DateTime StartUtc,
    int Capacity,
    string Status,
    string? Notes,
    string PublicSlug,
    DateTime CreatedAt,
    int AttendeesCount,
    int RemainingCapacity
);

public record CreateViewingDto(
    int PropertyId,
    DateTime StartUtc,
    int Capacity,
    string? Notes
);

public record AttendeeDto(
    int Id,
    int ViewingId,
    string Name,
    string Email,
    string Phone,
    DateTime RegisteredAt,
    bool CheckedIn,
    DateTime? CheckedInAt
);

public record CreateAttendeeDto(
    string Name,
    string Email,
    string Phone
);

public record PublicViewingDto(
    string Title,
    string Address,
    DateTime StartUtc,
    int Capacity,
    int RemainingCapacity,
    bool IsFull
);
