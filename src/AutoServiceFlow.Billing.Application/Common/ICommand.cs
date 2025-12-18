using MediatR;

namespace AutoServiceFlow.Billing.Application.Common;

public interface ICommand : IRequest<Result> { }
public interface ICommand<TResponse> : IRequest<Result<TResponse>> { }

