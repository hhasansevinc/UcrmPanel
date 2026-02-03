using Domain.Abstract;
using Domain.Entities;

namespace Domain.Repositories;

public interface IMailBoxDal : IRepository<MailBox>
{
    Task<List<MailBox>> GetMailBoxListWithAttachmentsAsync(int MailParameterId, CancellationToken cancellationToken = default);
}
