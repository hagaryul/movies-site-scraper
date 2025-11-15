using FluentValidation;
using movies_site_scraper.Models.Requests;

namespace movies_site_scraper.Validators;

public class ActorFilterRequestValidator : AbstractValidator<ActorFilterRequest>
{
    public ActorFilterRequestValidator(IConfiguration configuration)
    {
        var maxPageSize = configuration.GetValue<int>("PaginationSettings:MaxPageSize", 100);

        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize must be greater than 0")
            .LessThanOrEqualTo(maxPageSize).WithMessage($"PageSize cannot exceed {maxPageSize}");

        RuleFor(x => x.RankFrom)
            .GreaterThanOrEqualTo(0).WithMessage("RankFrom must be greater than or equal to 0")
            .When(x => x.RankFrom.HasValue);

        RuleFor(x => x.RankTo)
            .GreaterThanOrEqualTo(x => x.RankFrom ?? 0)
            .WithMessage("RankTo must be greater than or equal to RankFrom")
            .When(x => x.RankTo.HasValue && x.RankFrom.HasValue);
    }
}

