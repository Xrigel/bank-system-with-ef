using System.Globalization;

namespace BankSystem.Services.Models
{
    public class AccountCashOperation
    {
        public decimal Amount { get; }
        public DateTime Date { get; }
        public string Note { get; }

        public AccountCashOperation(decimal amount, DateTime date, string note = "")
        {
            this.Amount = amount;
            this.Date = date;
            this.Note = note;
        }

        public override string ToString()
        {
            string operationTypeDescription;
            if (this.Amount >= 0)
            {
                operationTypeDescription = "Credited to account";
            }
            else
            {
                operationTypeDescription = "Debited from account";
            }

            return $"{this.Date.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture)} {this.Note} : {operationTypeDescription} {this.Amount}.";
        }
    }
}
