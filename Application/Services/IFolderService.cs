using Domain.Dtos;

namespace Application.Services;

public interface IFolderService
{
    Task CreateAndSetupMemberFolderAsync(SetupBackendFolderDto setupBackendFolderDto);
}
