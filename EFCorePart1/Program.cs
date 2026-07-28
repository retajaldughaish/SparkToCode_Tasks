using EFCorePart1.Models;

namespace EFCorePart1
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {

                // Case 1 Add BankAccount

                //context.BankAccounts.Add(new BankAccount
                //{
                //    HolderName = "Retaj",
                //    Balance = 500
                //});
                //context.SaveChanges();


                // Case 2 Update BankAccount

                //BankAccount account = context.BankAccounts.FirstOrDefault(a => a.HolderName == "Retaj");

                //if (account != null)
                //{
                //    account.Balance += 100;
                //    context.SaveChanges();
                //}


                // Case 3 Select All BankAccounts

                //List<BankAccount> all = context.BankAccounts.ToList();
                //foreach (BankAccount a in all)
                //{
                //    Console.WriteLine($"{a.AccountId}: {a.HolderName} - {a.Balance}");
                //}


                // Case 4 Delete BankAccount

                Console.Write("Enter Account ID To Delete: ");
                int id = int.Parse(Console.ReadLine());

                BankAccount account = context.BankAccounts.FirstOrDefault (a => a.AccountId == id);

                if (account == null)
                {
                    Console.WriteLine("Account not Found");
                }
                else
                {
                    context.BankAccounts.Remove(account);
                    context.SaveChanges();
                }
            }
        }
    }
}
