using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.AnnouncmentFeature.UpdateAnnouncment;

public class UpdateAnnouncmentCommandHandler(IAnnouncementDal announcementDal , IUnitOfWork unitOfWork) : IRequestHandler<UpdateAnnouncmentCommand, Result>
{
    public async Task<Result> Handle(UpdateAnnouncmentCommand request, CancellationToken cancellationToken)
    {
        Announcement announcement = await announcementDal.FindAsync(x=>x.Id == request.Id);
        announcement.Title = request.Title;
        announcement.Content = request.Content;
        announcement.PublicationDate = request.PublicationDate;
        announcement.Status = request.Status;

        announcementDal.Update(announcement);
        await unitOfWork.SaveChangesAsync();
        return Result.Succeed();
    }
}