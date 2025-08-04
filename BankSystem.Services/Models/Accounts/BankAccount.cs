using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

public abstract class BankAccount
{
    public string Number { get; set; }
    public decimal Balance { get; set; }
    public string CurrencyCode { get; set; }
    public AccountOwner AccountOwner { get; set; }
    public int BonusPoints { get; set; }

    private readonly List<AccountCashOperation> operations = [];

    public abstract decimal Overdraft { get; }

    protected BankAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator numberGenerator)
#pragma warning disable CA1062 // Validate arguments of public methods
        : this(owner, currencyCode, numberGenerator.Generate(), 0m) { }
#pragma warning restore CA1062 // Validate arguments of public methods

    protected BankAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
#pragma warning disable CA1062 // Validate arguments of public methods
        : this(owner, currencyCode, numberGenerator(), 0m) { }
#pragma warning restore CA1062 // Validate arguments of public methods

    protected BankAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator numberGenerator, decimal initialBalance)
#pragma warning disable CA1062 // Validate arguments of public methods
        : this(owner, currencyCode, numberGenerator.Generate(), initialBalance) { }
#pragma warning restore CA1062 // Validate arguments of public methods

    protected BankAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
#pragma warning disable CA1062 // Validate arguments of public methods
        : this(owner, currencyCode, numberGenerator(), initialBalance) { }
#pragma warning restore CA1062 // Validate arguments of public methods

    private BankAccount(AccountOwner owner, string currencyCode, string number, decimal initialBalance)
    {
        this.AccountOwner = owner ?? throw new ArgumentNullException(nameof(owner));
        this.CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? throw new ArgumentException("Invalid currency code.", nameof(currencyCode)) : currencyCode;
        this.Number = string.IsNullOrWhiteSpace(number) ? throw new ArgumentException("Account number must be generated.", nameof(number)) : number;
        this.Balance = initialBalance;
        this.BonusPoints = 0;

        owner.Add(this);
    }

#pragma warning disable CA1002 // Do not expose generic lists
#pragma warning disable CA1024 // Use properties where appropriate
    public List<AccountCashOperation> GetAllOperations() => new(this.operations);
#pragma warning restore CA1024 // Use properties where appropriate
#pragma warning restore CA1002 // Do not expose generic lists

    public void Deposit(decimal amount, DateTime date, string note = "")
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be positive.", nameof(amount));
        }

        this.Balance += amount;
        this.BonusPoints += this.CalculateDepositRewardPoints(amount);
        this.operations.Add(new AccountCashOperation(amount, date, note));
    }

    public void Withdraw(decimal amount, DateTime date, string note = "")
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdraw amount must be positive.", nameof(amount));
        }

        if (this.Balance - amount < -this.Overdraft)
        {
            throw new InvalidOperationException("Withdrawal exceeds overdraft limit.");
        }

        this.Balance -= amount;
        this.BonusPoints += this.CalculateWithdrawRewardPoints(amount);
        this.operations.Add(new AccountCashOperation(-amount, date, note));
    }

    public override string ToString()
    {
        return $"{this.AccountOwner}. No:{this.Number}. Balance: {this.Balance}{this.CurrencyCode}.\\n\"";
    }

    protected abstract int CalculateDepositRewardPoints(decimal amount);
    protected abstract int CalculateWithdrawRewardPoints(decimal amount);
}
