using APIFootballScout.Domain.Repository;
using APIFootballScout.Infrastructure.Persistence.Repositories;
using APIFootballScout.Infrastructure.Persistence.Transactions;

namespace APIFootballScout.Application.User
{
    public class DeleteUserUseCase(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IAcompanhamentoRepository acompanhamentoRepository,
        IShortlistRepository shortlistRepository,
        IRelatorioRepository relatorioRepository,
        IUnitOfWork unitOfWork)
    {
        public Task Execute(Guid userId, CancellationToken cancellationToken = default) =>
           unitOfWork.ExecuteInTransactionAsync(async () =>
           {
               await acompanhamentoRepository.RemoverTodosDoOlheiroAsync(userId, cancellationToken);
               await shortlistRepository.RemoverTodasDoOlheiroAsync(userId, cancellationToken);
               await relatorioRepository.RemoverTodosDoOlheiroAsync(userId, cancellationToken);
               await refreshTokenRepository.RemoverTodosDoUsuarioAsync(userId, cancellationToken);
               await userRepository.RemoverAsync(userId, cancellationToken);
           }, cancellationToken);
    }
}