namespace BankingSystem.Application.Accounts.Queries.GetAccountById
{
    public class GetAccountByIdQuery
    {
        public int Id { get; set; }

        public GetAccountByIdQuery(int id)
        {
            Id = id;
        }
    }
}
