namespace Core.Application.UseCases;

public interface IUseCase<in TCommand, TOutput>
{
    Task<TOutput> Execute(TCommand command);
}