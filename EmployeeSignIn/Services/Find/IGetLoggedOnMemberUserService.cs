namespace Portal.EmployeeSignIn.Services.Find
{
    public interface IGetLoggedOnMemberUserService
    {
        string Setting(string token, string key);
    }
}
