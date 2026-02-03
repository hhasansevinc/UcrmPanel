using Application.ResultPattern;
using MediatR;

namespace Application.Features.MemberFeature.SetMemberInvoiceInfo;

public sealed record SetMemberInvoiceInfoCommand(int Id,
                                                      int MemberId,
                                                      string Title,
                                                      string TaxOffice,
                                                      string TaxNumber,
                                                      string AddressStreet,
                                                      string AddressDistrict,
                                                      string AddressAvenue,
                                                      int AddressPostalCode,
                                                      string AddressCity,
                                                      string AddressTown,
                                                      string AddressCountry,
                                                      string PhoneNumber,
                                                      bool IsEInvoiceRegistered,
                                                      bool IsDefaultInfo , string EmailAddress) : IRequest<Result>;
