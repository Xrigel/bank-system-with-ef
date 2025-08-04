using BankSystem.EF.Entities;
using BankSystem.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services.Services
{
    public class AccountService : IDisposable
    {
        private readonly BankContext _context;
        private bool _disposed;

        public AccountService(BankContext context)
        {
            this._context = context;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    this._context.Dispose();
                }
                this._disposed = true;
            }
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        public IReadOnlyList<BankAccountFullInfoModel> GetBankAccountsFullInfo()
        {
            return this._context.BankAccounts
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
                .ToList();
        }
    }
}
