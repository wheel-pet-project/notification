using Core.Domain;
using FluentResults;

namespace Core.Ports.Postgres;

public interface ISentEmailRepository
{
    Task<Result> Add(SentEmail email);

    Task<Result> AddRange(ICollection<SentEmail> emails);
}