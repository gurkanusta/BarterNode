using BarterNode.Application.Adverts.Dtos;
using BarterNode.Application.Common;
using MediatR;

namespace BarterNode.Application.Adverts.Queries;

/// <summary>
/// Aktif ilanları listeleyen sorgu (CQRS - Query).
/// </summary>
public sealed record GetAdvertsQuery : IRequest<Result<IReadOnlyList<AdvertDto>>>;
