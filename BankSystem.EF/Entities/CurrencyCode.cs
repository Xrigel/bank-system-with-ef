using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities
{
    [Table("currency_code")]
    public class CurrencyCode
    {
        [Key]
        [Column("currency_code_id")]
        public int Id { get; set; }

        [Column("currency_code")]
        public string CurrenciesCode { get; set; } = string.Empty;

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public ICollection<BankAccount> BankAccounts { get; set; } = [];
    }
}
