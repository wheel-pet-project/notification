using Core.Domain;
using FluentResults;

namespace Core.Ports.Postgres;

public interface IFailedEmailRepository
{
    Task<Result> Add(FailedEmail email);
    
    Task<Result<ICollection<FailedEmail>>> GetFailedEmails(int limit);
    
    Task<Result> DeleteFailedEmail(Guid id);
    
    Task<Result> DeleteRangeFailedEmails(ICollection<Guid> ids);
}