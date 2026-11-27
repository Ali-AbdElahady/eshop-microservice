using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[Start] Handle request {Request} - Response {Response} - RequestData {RequestData}",
            typeof(TRequest).Name, typeof(TResponse).Name, request);

        var timer = Stopwatch.StartNew();

        try
        {
            var response = await next(cancellationToken);
            return response;
        }
        catch (Exception exception)
        {
            logger.LogError(exception,
                "[Error] Failed handling request {Request} - Response {Response}",
                typeof(TRequest).Name, typeof(TResponse).Name);
            throw;
        }
        finally
        {
            timer.Stop();

            if (timer.Elapsed.TotalSeconds > 3)
            {
                logger.LogWarning(
                    "[Performance] Request {Request} took {ElapsedMilliseconds} ms",
                    typeof(TRequest).Name, timer.Elapsed.TotalMilliseconds);
            }

            logger.LogInformation(
                "[End] Handled request {Request} - Response {Response} in {ElapsedMilliseconds} ms",
                typeof(TRequest).Name, typeof(TResponse).Name, timer.Elapsed.TotalMilliseconds);
        }
    }
}
