using MediatR;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Common.Abstractions.Messaging;

public interface IQueryHandler<in TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;