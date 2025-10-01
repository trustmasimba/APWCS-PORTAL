namespace Portal.Staff.FactoryInspection.Services
{
    public interface IFactorySecurityFeatureService
    {
        string GenerateFactoryCertificateNumber();
        string GenerateFactoryVerificationCode();
        string GenerateFactoryDigitalSignature(string content);
        byte[] GenerateFactoryQrCode(string content);
        byte[] GenerateFactoryDigitalStamp();

    }
}
