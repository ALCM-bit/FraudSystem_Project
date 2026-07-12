using FluentAssertions;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;
using FraudSystem.Infrastructure.Persistence.Repositories;
using FraudSystemProject.Infrastructure.Tests.TestSupport;

namespace FraudSystemProject.Infrastructure.Tests.Repositories;


public class AccountRepositoryTest
{
    private DynamoDbLocalTestContext _context = null!;
    private AccountRepository _accountRepository = null!;
    private Account? _createdAccount;

    [SetUp]
    public async Task Setup()
    {
        _context = await DynamoDbLocalTestContext.Create();
        _accountRepository = _context.AccountRepository;
    }

    [TearDown]
    public async Task TearDown()
    {
        if (_createdAccount is not null)
        {
            await _context.DeleteAccount(_createdAccount);
        }

        await _context.DisposeAsync();
    }

    [Test]
    public async Task GivenAValidAccount_WhenCreateAccountAsync_ThenAccountCreated()
    {
        var account = new Account(
            new Cpf("120.956.284-70"), 
            new AgencyNumber("0769"), 
            new AccountNumber($"{Random.Shared.Next(1000000, 9999999)}-4"), 
            new PixLimit(3233.90m)
            );
        
        await _accountRepository.Create(account);
        _createdAccount = account;
        
        var accountSaved = await _accountRepository
            .GetByAgencyAndAccount(account.AgencyNumber.Number, account.AccountNumber.Number);

        accountSaved.Should().NotBeNull();
        accountSaved!.AccountNumber.Should().Be(account.AccountNumber);
        accountSaved!.AgencyNumber.Should().Be(account.AgencyNumber);
        accountSaved!.Cpf.Should().Be(account.Cpf);
        accountSaved!.TransactionPixLimit.Should().Be(account.TransactionPixLimit);
    }
    
    
    [Test]
    public async Task GivenAValidAccount_WhenCreateExistingAccount_ThenShouldThrowAccountAlreadyExistsException()
    {
        var account = new Account(
            new Cpf("120.956.284-70"), 
            new AgencyNumber("0769"), 
            new AccountNumber($"{Random.Shared.Next(1000000, 9999999)}-4"), 
            new PixLimit(3233.90m)
        );
        
        await _accountRepository.Create(account);
        _createdAccount = account;
        
        var action = async () => await _accountRepository.Create(account);

        await action
            .Should()
            .ThrowAsync<AccountAlreadyExistsException>()
            .WithMessage("Account already exists");;
        
    }
}
