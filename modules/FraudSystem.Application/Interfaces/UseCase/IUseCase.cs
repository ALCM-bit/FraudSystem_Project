namespace FraudSystem.Application.Interfaces.UseCase;

public interface IUseCase<TRequest, TResponse>
{
    public Task<TResponse> ExecuteAsync(TRequest request);
}

public interface IUseCase<TRequest>
{
    public Task ExecuteAsync(TRequest request);
}

public interface IUseCaseNoRequest<TResponse>
{
    public Task<TResponse> ExecuteAsync();
}