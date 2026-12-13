namespace CSharpStudy
{
    internal class BankAccount
    {
        public string OwnerName { get; init; }
        public decimal Balance { get; private set; }

        public BankAccount(string ownerName, decimal initialBalance)
        {
            OwnerName = ownerName;
            Balance = initialBalance;
        }

        internal void Deposit(decimal amount) => Balance += amount;

        internal bool Withdraw(decimal amount)
        {
            if (Balance - amount < 0) return false;

            Balance -= amount;
            return true;
        }

        internal void Show()
        {
            Console.WriteLine($"OwnerName:{OwnerName} 残高:{Balance}");
        }
    }

    internal class Account
    {
        //static void Main()
        //{
        //    BankAccount bankAccount = new BankAccount("Masa", 100);

        //    bankAccount.Deposit(10m);
        //    bankAccount.Withdraw(200m);
        //    bankAccount.Withdraw(100m);
        //    bankAccount.Show();
        //}
    }
}
