using BankSystem.Services.Models.Accounts;
using System.Text.RegularExpressions;

namespace BankSystem.Services.Models
{
    public class AccountOwner
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        private readonly List<BankAccount> _bankAccounts;

        public AccountOwner(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("First name cannot be null or empty.", nameof(firstName));
            }
            this.FirstName = firstName;

            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Last name cannot be null or empty.", nameof(lastName));
            }
            this.LastName = lastName;

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email format.", nameof(email));
            }
            this.Email = email;

            this._bankAccounts = [];
        }

        public override string ToString()
        {
            return $"{this.FirstName} {this.LastName}, {this.Email}.";
        }

        public void Add(BankAccount account)
        {
            ArgumentNullException.ThrowIfNull(account);
            if (!this._bankAccounts.Contains(account))
            {
                this._bankAccounts.Add(account);
            }
        }

        public IReadOnlyList<BankAccount> Accounts()
        {
            return this._bankAccounts.AsReadOnly();
        }
    }
}
