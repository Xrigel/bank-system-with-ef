using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public abstract class BankAccount
    {
        private readonly List<AccountCashOperation> _operations;

        public string Number { get; }
        public decimal Balance { get; protected set; }
        public string CurrencyCode { get; }
        public AccountOwner AccountOwner { get; }
        public int BonusPoints { get; protected set; }
        public abstract decimal Overdraft { get; }
        protected BankAccount(AccountOwner accountOwner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance = 0)
            : this(accountOwner, currencyCode, () => uniqueNumberGenerator.Generate(), initialBalance)
        {
        }
        protected BankAccount(AccountOwner accountOwner, string currencyCode, Func<string> numberGenerator, decimal initialBalance = 0)
        {
            this.AccountOwner = accountOwner ?? throw new ArgumentNullException(nameof(accountOwner));
            this.CurrencyCode = currencyCode ?? throw new ArgumentNullException(nameof(currencyCode));
            this.Number = numberGenerator?.Invoke() ?? throw new ArgumentNullException(nameof(numberGenerator));
            this.Balance = initialBalance;
            this._operations = [];
            this.AccountOwner.Add(this);

            if (initialBalance > 0)
            {
                this._operations.Add(new AccountCashOperation(initialBalance, DateTime.Now, "Initial Deposit"));
            }
        }


        public IReadOnlyList<AccountCashOperation> GetAllOperations()
        {
            return this._operations.AsReadOnly();
        }

        public void Deposit(decimal amount, DateTime date, string note = "")
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");
            }

            this.Balance += amount;
            this.BonusPoints += this.CalculateDepositRewardPoints(amount);
            this._operations.Add(new AccountCashOperation(amount, date, note));
        }

        public void Withdraw(decimal amount, DateTime date, string note = "")
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive.");
            }

            if (this.Balance + this.Overdraft < amount)
            {
                throw new InvalidOperationException("Insufficient funds.");
            }

            this.Balance -= amount;
            this.BonusPoints += this.CalculateWithdrawRewardPoints(amount);
            this._operations.Add(new AccountCashOperation(-amount, date, note));
        }

        protected internal abstract int CalculateDepositRewardPoints(decimal amount);
        protected internal abstract int CalculateWithdrawRewardPoints(decimal amount);

        public override string ToString()
        {
            return $"{this.AccountOwner.FirstName} {this.AccountOwner.LastName}, {this.AccountOwner.Email}. No:{this.Number}. Balance: {this.Balance}{this.CurrencyCode}.\\n";
        }
    }
}
