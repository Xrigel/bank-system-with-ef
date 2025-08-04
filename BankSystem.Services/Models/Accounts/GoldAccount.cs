using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class GoldAccount : BankAccount
    {
        public const decimal GoldDepositCostPerPoint = 10M;
        public const decimal GoldWithdrawCostPerPoint = 5M;
        public const decimal GoldBalanceCostPerPoint = 5M;

        public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            this.InitializeBonusPoints();
        }

        public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBonusPoints();
        }

        public override decimal Overdraft => 3 * this.BonusPoints;

        protected internal override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(
                Math.Ceiling(this.Balance / GoldBalanceCostPerPoint) +
                Math.Ceiling(amount / GoldDepositCostPerPoint), 0);
        }

        protected internal override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(
                Math.Ceiling(this.Balance / GoldBalanceCostPerPoint) +
                Math.Ceiling(amount / GoldWithdrawCostPerPoint), 0);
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
