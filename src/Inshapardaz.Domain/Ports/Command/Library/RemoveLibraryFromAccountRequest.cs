using Inshapardaz.Domain.Adapters;
using Inshapardaz.Domain.Adapters.Repositories;
using Inshapardaz.Domain.Adapters.Repositories.Library;
using Inshapardaz.Domain.Exception;
using Inshapardaz.Domain.Models;
using Paramore.Brighter;

namespace Inshapardaz.Domain.Ports.Command.Library;

public class RemoveLibraryFromAccountRequest(int libraryId, int accountId) : LibraryBaseCommand(libraryId)
{
    public int AccountId { get; } = accountId;
}

public class RemoveLibraryFromAccountRequestHandler(
    ILibraryRepository libraryRepository,
    IAccountRepository accountRepository,
    IUserHelper userHelper)
    : RequestHandlerAsync<RemoveLibraryFromAccountRequest>
{
    [LibraryAuthorize(1, Role.Admin, Role.LibraryAdmin)]
    public override async Task<RemoveLibraryFromAccountRequest> HandleAsync(RemoveLibraryFromAccountRequest command, CancellationToken cancellationToken = new CancellationToken())
    {
        // A library's last LibraryAdmin would otherwise be able to remove themselves (or be
        // removed by another library admin), leaving the library with no one able to manage it.
        // Only the site admin can do that.
        if (!userHelper.IsAdmin)
        {
            var target = await accountRepository.GetLibraryAccountById(command.LibraryId, command.AccountId, cancellationToken);
            if (target != null && target.Role == Role.LibraryAdmin)
            {
                var adminCount = await accountRepository.CountLibraryAdmins(command.LibraryId, cancellationToken);
                if (adminCount <= 1)
                {
                    throw new ForbiddenException("This is the only library admin left. Only the site admin can remove them.");
                }
            }
        }

        await libraryRepository.RemoveLibraryFromAccount(command.LibraryId, command.AccountId, cancellationToken);

        return await base.HandleAsync(command, cancellationToken);
    }
}
