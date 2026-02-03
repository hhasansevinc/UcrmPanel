using Application.ResultPattern;
using Domain.Repositories;
using MediatR;

namespace Application.Features.MottoFeature.GetMotto;

public class GetMottoQueryHandler(IMottoDal mottoDal) : IRequestHandler<GetMottoQuery, DataResult<GetMottoQueryResponse>>
{
    public async Task<DataResult<GetMottoQueryResponse>> Handle(GetMottoQuery request, CancellationToken cancellationToken)
    {
        var mottos = await mottoDal.GetAllAsync(); 
        if (mottos == null || !mottos.Any())
        {
            return DataResult<GetMottoQueryResponse>.Failure("Hiç motto bulunamadı.");
        }

        var random = new Random();
        var selected = mottos[random.Next(mottos.Count)];

        var response = new GetMottoQueryResponse
        {
            Quotes = selected.Quotes,
            Writer = selected.Writer
        };

        return DataResult<GetMottoQueryResponse>.Succeed(response);
    }
}
