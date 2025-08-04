using BankSystem.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services.Services
{
    public class BankAccountFullInfoModel
    {
        public int BankAccountId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public int BonusPoints { get; set; }
    }

    public class AccountService : IDisposable
    {
        private readonly BankContext _dbContext;
        private bool _disposed;

        public AccountService(BankContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IReadOnlyList<BankAccountFullInfoModel>> GetBankAccountsFullInfo()
        {
            return await this._dbContext.Accounts
                .Include(a => a.AccountOwner)
                .Include(a => a.CurrencyCode)
                .Select(a => new BankAccountFullInfoModel
                {
                    BankAccountId = a.Id,
                    FirstName = a.AccountOwner.FirstName,
                    LastName = a.AccountOwner.LastName,
                    AccountNumber = a.Number,
                    Balance = a.Balance,
                    CurrencyCode = a.CurrencyCode.CurrenciesCode,
                    BonusPoints = a.BonusPoints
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
