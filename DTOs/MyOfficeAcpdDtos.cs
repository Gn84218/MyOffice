namespace BackendTest.DTOs;

public record MyOfficeAcpdResponse(
    string AcpdSid,
    string? AcpdCname,
    string? AcpdEname,
    string? AcpdSname,
    string? AcpdEmail,
    byte? AcpdStatus,
    bool? AcpdStop,
    string? AcpdStopMemo,
    string? AcpdLoginID,
    string? AcpdLoginPWD,
    string? AcpdMemo,
    DateTime? AcpdNowDateTime,
    string? AcpdNowID,
    DateTime? AcpdUPDDateTime,
    string? AcpdUPDID
);

public record CreateMyOfficeAcpdRequest(
    string? AcpdCname,
    string? AcpdEname,
    string? AcpdSname,
    string? AcpdEmail,
    byte? AcpdStatus,
    bool? AcpdStop,
    string? AcpdStopMemo,
    string? AcpdLoginID,
    string? AcpdLoginPWD,
    string? AcpdMemo,
    string? AcpdNowID
);

public record UpdateMyOfficeAcpdRequest(
    string? AcpdCname,
    string? AcpdEname,
    string? AcpdSname,
    string? AcpdEmail,
    byte? AcpdStatus,
    bool? AcpdStop,
    string? AcpdStopMemo,
    string? AcpdLoginID,
    string? AcpdLoginPWD,
    string? AcpdMemo,
    string? AcpdUPDID
);