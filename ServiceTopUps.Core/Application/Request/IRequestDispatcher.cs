namespace ServiceTopUps.Core.Application.Request
{
    public interface IRequestDispatcher
    {
        Task<TResponse> Send<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest<TResponse>;
    }
}
