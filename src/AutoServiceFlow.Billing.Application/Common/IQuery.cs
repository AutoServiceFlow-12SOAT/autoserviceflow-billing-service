using MediatR;

namespace AutoServiceFlow.Billing.Application.Common;

public interface IQuery<TResponse> : IRequest<TResponse> { }

