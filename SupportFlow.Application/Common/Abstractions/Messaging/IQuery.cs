using MediatR;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Common.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;