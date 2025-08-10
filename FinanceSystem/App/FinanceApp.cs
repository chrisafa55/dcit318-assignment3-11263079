using System;
using System.Collections.Generic;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Accounts;
using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Processors;

namespace FinanceManagementSystem.App
{
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            var account = new SavingsAccount("ACC12345", 1000m);

            var t1 = new Transaction(1, DateTime.Now, 200m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 350m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 500m, "Entertainment");

            ITransactionProcessor mobileMoney = new MobileMoneyProcessor();
            ITransactionProcessor bankTransfer = new BankTransferProcessor();
            ITransactionProcessor cryptoWallet = new CryptoWalletProcessor();

            mobileMoney.Process(t1);
            account.ApplyTransaction(t1);

            bankTransfer.Process(t2);
            account.ApplyTransaction(t2);

            cryptoWallet.Process(t3);
            account.ApplyTransaction(t3);

            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine("\nTransaction Summary:");
            foreach (var tr in _transactions)
            {
                Console.WriteLine($"{tr.Id}: {tr.Category} - {tr.Amount:C} on {tr.Date}");
            }
        }
    }
}
