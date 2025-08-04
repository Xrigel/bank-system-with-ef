using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities
{
    [Table("bank_account")]
    public class BankAccount
    {
        [Key]
        [Column("bank_account_id")]
        public int Id { get; set; }

        [Column("account_number")]
        public string Number { get; set; } = string.Empty;

        [Column("balance")]
        public decimal Balance { get; set; }

        [Column("bonus_points")]
        public int BonusPoints { get; set; }

        [Column("overdraft")]
        public decimal Overdraft { get; set; }

        [Column("account_type")]
        public string AccountType { get; set; } = string.Empty;

        [Column("account_owner_id")]
        [ForeignKey("AccountOwner")]
        public int AccountOwnerId { get; set; }
        public AccountOwner AccountOwner { get; set; } = null!;

        [Column("currency_code_id")]
        [ForeignKey("CurrencyCode")]
        public int CurrencyCodeId { get; set; }
        public CurrencyCode CurrencyCode { get; set; } = null!;

        public ICollection<AccountCashOperation> Operations { get; set; } = [];
    }
}
