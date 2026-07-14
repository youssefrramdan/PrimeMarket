namespace Cartora.Contracts.Users
{
    public record ChangePasswordRequest(
        string CurrentPassword,
        string NewPassword
    );
}
