namespace ECommerce.Core.Repos
{
    public interface IAccountRepo
    {
        Task MergeGuestCartOnLoginAsync(string userId);
    }
}