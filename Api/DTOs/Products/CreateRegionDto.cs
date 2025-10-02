using MediatR;

namespace Api.DTOs.Products;

public sealed record CreateRegionDto(
    string Name,
    int CountryId
) : IRequest<int>;
