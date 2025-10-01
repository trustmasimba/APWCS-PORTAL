namespace Portal.Claims.Dtos;

public class VerificationCodeResponseDto
{
    public bool IsVerified { get; set; }
    public long ReferenceNumber { get; set; }
}