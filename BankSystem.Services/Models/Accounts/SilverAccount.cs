using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class SilverAccount : BankAccount
    {
        public const decimal SilverDepositCostPerPoint = 5M;
        public const decimal SilverWithdrawCostPerPoint = 2M;
        public const decimal SilverBalanceCostPerPoint = 100M;

        public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public override decimal Overdraft => 2 * this.BonusPoints;

        protected internal override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(
                Math.Floor(this.Balance / SilverBalanceCostPerPoint) +
                Math.Floor(amount / SilverDepositCostPerPoint), 0);
        }

        protected internal override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(
                Math.Floor(this.Balance / SilverBalanceCostPerPoint) +
                Math.Floor(amount / SilverWithdrawCostPerPoint), 0);
        }

        private void InitializeBonusPoints()
        {
            if (this.Balance > 0)
            {
                this.BonusPoints += this.CalculateDepositRewardPoints(this.Balance);
            }
        }
    }
}
