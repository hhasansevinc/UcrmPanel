using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.LicenceFeature.LicenceActivation
{
    public class LicenceActivationCommandHandler(ILicenceKeyDal licenceKeyDal ,ILicenceDal licenceDal , IUnitOfWork unitOfWork) : IRequestHandler<LicenceActivationCommand, DataResult<LicenceActivationResponse>>
    {
        public async Task<DataResult<LicenceActivationResponse>> Handle(LicenceActivationCommand request, CancellationToken cancellationToken)
        {
            // 1. Lisans anahtarı var mı?
            LicenceKey licenceKey = await licenceKeyDal.FindAsync(x => x.LicenceKeyNumber == request.LicenceKey);
            if (licenceKey == null)
                return DataResult<LicenceActivationResponse>.Failure("Lisans anahtarı yanlış, eksik ya da hatalı.");

            // 2. Satış kontrolü
            if (licenceKey.SaleId == null)
                return DataResult<LicenceActivationResponse>.Failure("Lisans anahtarının satışı yapılmamış. Lütfen CRM yöneticinizle iletişime geçin.");

            // 3. Aktiflik kontrolü
            if (licenceKey.IsActivated)
                return DataResult<LicenceActivationResponse>.Failure("Lisans anahtarı zaten aktive edilmiş. Lütfen başka bir anahtar giriniz.");

            // 4. Süre kontrolü
            if (licenceKey.IsExpired)
                return DataResult<LicenceActivationResponse>.Failure("Lisans anahtarının süresi bitmiş. Lütfen CRM yöneticinizle iletişime geçin.");

            var licence = await licenceDal.FindAsync(x => x.Id == licenceKey.LicenceId);
            if (licence == null)
                return DataResult<LicenceActivationResponse>.Failure("Lisans bilgisi bulunamadı.");

            DateTime AddedOldExpri = await licenceDal.GetMemberLicenceEndDate(request.MemberId, request.CrmUserId);
            licenceKey.MemberId = request.MemberId;
            licenceKey.IsActivated = true;
            licenceKey.ActivationDate = DateTime.Now;
            licenceKey.ExpireDeadline = AddedOldExpri.AddDays(licence.PeriodeDay);
            licenceKey.CrmUserId = request.CrmUserId;
            licenceKeyDal.Update(licenceKey);
            await unitOfWork.SaveChangesAsync();
            LicenceActivationResponse licenceActivationResponse = new()
            {
                TargetUserId = request.CrmUserId,
                AddedDaysCount = licence.PeriodeDay,
            };
            return DataResult<LicenceActivationResponse>.Succeed(licenceActivationResponse,"Lisansınız başarıyla aktive edilmiştir.");
        }
    }
}