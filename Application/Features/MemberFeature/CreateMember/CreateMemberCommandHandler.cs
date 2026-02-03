using Application.Helpers.Firewall;
using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.MemberFeature.CreateMember;

public class CreateMemberCommandHandler(IMemberDal memberDal,ICurrentUserService currentUserService, IDataBaseService dataBaseService, IFolderService folderService, IUnitOfWork unitOfWork, IisHelper iisHelper) : IRequestHandler<CreateMemberCommand, Result>
{
    public async Task<Result> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var allMembers = await memberDal.GetWhere(x => true);
        int maxMemberNumber = allMembers.Any() ? allMembers.Max(m => m.MemberNumber) : 1000;
        int newMemberNumber = maxMemberNumber + 1;

        bool IsPortAvailable = PortHelpers.IsPortAvailable(newMemberNumber);
        if (!IsPortAvailable) return Result.Failure("İstenilen Port Müsait Değil Lütfen Başka Portu kullanın");

        bool IsPortRuleOk = PortHelpers.AddFirewallRule(newMemberNumber, $"{newMemberNumber} Crm Rule");
        if (!IsPortRuleOk) return Result.Failure("Firewall kuralı yazılırken hata oluştu lütfen server yöneticisi ile iletişime geçin");
        var newMember = new Member
        {
            FirmName = request.FirmName,
            ContactPerson = request.ContactPerson,
            PhoneNumber = request.PhoneNumber,
            EmailAdress = request.EmailAdress,
            MemberHost = request.MemberHost,
            MemberNumber = newMemberNumber,
            CreatedDistributorId = currentUserService.DistributorId ?? 1,
            MemberPort = newMemberNumber.ToString(),
            IntegratedProgram = request.IntegrationPrograms
        };
        await memberDal.AddAsync(newMember);
        await unitOfWork.SaveChangesAsync();
        await dataBaseService.CreateMemberDatabaseAsync(newMemberNumber);
        await dataBaseService.AddDefaultDataToMemberDatabaseAsync(newMemberNumber);
        await dataBaseService.CreateContactPersonSyncProcedure(newMemberNumber);
        await dataBaseService.CreateFirmAdressSyncProcedure(newMemberNumber);
        await dataBaseService.CreateFirmSyncProcedure(newMemberNumber);
        await dataBaseService.CreatePlacedOrderSyncProcedure(newMemberNumber);
        await dataBaseService.CreateReceivedOrderSyncProcedure(newMemberNumber);
        string TargetFolderPath = $"C:\\inetpub\\vhosts";
        SetupBackendFolderDto setupBackendFolderDto = new()
        {
            TargetFolderPath = TargetFolderPath,
            newMemberNumber = newMemberNumber,
            FirstUserEmail = request.EmailAdress,
            FirstUserName = request.MainUserName,
            FirstUserSurName = request.MainUserName
        };
        await folderService.CreateAndSetupMemberFolderAsync(setupBackendFolderDto);
        var iisResult = iisHelper.CreateAppPoolAndSite(TargetFolderPath, newMemberNumber.ToString(), newMemberNumber);
        if (!iisResult.Success) return Result.Failure(iisResult.Message);
        return Result.Succeed($"Üye başarıyla oluşturuldu. Üye No: {newMemberNumber}");
    }
}
