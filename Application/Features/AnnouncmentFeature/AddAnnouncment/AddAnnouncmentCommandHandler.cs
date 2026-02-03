using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using MediatR;

namespace Application.Features.AnnouncmentFeature.AddAnnouncment;

public class AddAnnouncmentCommandHandler(IAnnouncementDal announcementDal, IUnitOfWork unitOfWork) : IRequestHandler<AddAnnouncmentCommand, Result>
{
    public async Task<Result> Handle(AddAnnouncmentCommand request, CancellationToken cancellationToken)
    {

        Announcement announcement = new()
        {
            Content = request.Content,
            PublicationDate = request.PublicationDate,
            Title = request.Title,
        };
        await announcementDal.AddAsync(announcement);
        await unitOfWork.SaveChangesAsync();
        return Result.Succeed();
    }
}
