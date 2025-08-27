namespace BookManagementSystem.Helper
{
    public interface IDnsChecker
    {
        Task<bool> DomainHasMxRecordAsync(string email);
    }
}
