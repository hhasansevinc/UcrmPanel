using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.LicenceFeature.CreateLicence;

public sealed record CreateLicenceCommand(string Name,
                                          string Description,
                                          string Code,
                                          int PeriodeDay,
                                          int ValidityMountCount,
                                          int LicenceGroupId,
                                          List<AddLicencePrice> LicencePrices) :IRequest<Result>;
public sealed record AddLicencePrice(int LicenceId,
                                     decimal Price,
                                     decimal DiscountRate,
                                     decimal NetPrice,
                                     DateTime StartDate,
                                     DateTime? EndDate,
                                     PriceType PriceType);
