using FluentValidation;
using movies_site_scraper.Models.DTOs;

namespace movies_site_scraper.Validators;

public class UpdateActorValidator : AbstractValidator<UpdateActorDto>
{
    public UpdateActorValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Rank)
            .GreaterThan(0).WithMessage("Rank must be a positive integer")
            .When(x => x.Rank.HasValue);

        RuleFor(x => x.ImageUrl)
            .Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
            .WithMessage("ImageUrl must be a valid URL");

        RuleFor(x => x.ProfileUrl)
            .Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.ProfileUrl))
            .WithMessage("ProfileUrl must be a valid URL");

        RuleFor(x => x.KnownFor)
            .Must(x => x == null || x.Count <= 10)
            .WithMessage("KnownFor cannot have more than 10 items");

        RuleForEach(x => x.KnownFor)
            .MaximumLength(200).WithMessage("Each KnownFor item cannot exceed 200 characters");

        RuleFor(x => x.Bio)
            .MaximumLength(2000).WithMessage("Bio cannot exceed 2000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Bio));
    }

    private bool BeAValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}

