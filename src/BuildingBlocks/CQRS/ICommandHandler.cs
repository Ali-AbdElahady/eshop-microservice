using MediatR;
namespace BuildingBlocks.CQRS
{
    public interface ICommandHandler<in TCommand,TResponse> : IRequestHandler<TCommand, TResponse> 
        where TCommand : ICommand<TResponse>
        where TResponse : notnull { }
    public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand,uint> where TCommand : ICommand<uint> { }
}
