using MediatR;
using JourneyMentor.Core.Application.Dtos;

namespace JourneyMentor.Core.Application.Queries;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
