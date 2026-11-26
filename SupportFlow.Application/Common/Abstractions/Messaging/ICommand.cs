using MediatR;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Common.Abstractions.Messaging;

public interface ICommand : IRequest<Result>;
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;