namespace Portal.QRCodes.Services.Find
{
    public interface IGetQRCodeService
    {
        string ImageUrl(string callbackUrl);

        string Captcha1(int width, int height, string validate);

        string Captcha(string captchatxt);
    }
}
