using BankSystem.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services.Services
{
    public class AccountOwnerTotalBalanceModel
    {
        public int AccountOwnerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class OwnerService : IDisposable
    {
        private readonly BankContext _dbContext;
        private bool _disposed;

        public OwnerService(BankContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IReadOnlyList<AccountOwnerTotalBalanceModel>> GetAccountOwnersTotalBalance()
        {
            return await this._dbContext.AccountOwners
                .Include(ao => ao.BankAccounts)
                .Select(ao => new AccountOwnerTotalBalanceModel
                {
                    AccountOwnerId = ao.Id,
                    FirstName = ao.FirstName,
                    LastName = ao.LastName,
                    Email = ao.Email,
                    Total = ao.BankAccounts.Sum(ba => ba.Balance)
                })
                .ToListAsync();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    this._dbContext.Dispose();
                }

                this._disposed = true;
            }
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
