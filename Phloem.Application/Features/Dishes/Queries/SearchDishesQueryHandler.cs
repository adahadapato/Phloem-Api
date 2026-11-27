using MediatR;
using Phloem.Application.Features.Dishes.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Search;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Dishes.Queries;

public sealed class SearchDishesQueryHandler(IDishRepository dishes, IDishNameIndex names, IFileStorage storage)
    : IRequestHandler<SearchDishesQuery, Result<PagedResult<DishCardDto>>>
{
    public async Task<Result<PagedResult<DishCardDto>>> Handle(SearchDishesQuery query, CancellationToken ct)
    {
        var page = new PageRequest { Page = query.Page, PageSize = query.PageSize };

        // "Sounds-like": also the dishes of names that sound like the search ("kelly wally" → Kelewele)
        var search = query.Search?.Trim();
        IReadOnlyCollection<Guid> soundsLike = string.IsNullOrEmpty(search)
            ? []
            : SoundsLike.FindNames(search, await names.GetAsync(ct));

        var paged = await dishes.SearchAsync(
            query.Country, query.Category, search, query.VendorId, query.Sort, page, soundsLike, ct);

        var items = paged.Items.Select(d => DishCardDto.From(d, storage)).ToList();
        return new PagedResult<DishCardDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }
}