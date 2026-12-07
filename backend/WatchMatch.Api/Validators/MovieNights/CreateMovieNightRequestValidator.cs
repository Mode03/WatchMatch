using FluentValidation;
using WatchMatch.Api.DTOs.MovieNights;

namespace WatchMatch.Api.Validators.MovieNights;

public class CreateMovieNightRequestValidator : AbstractValidator<CreateMovieNightRequest>
{
    public CreateMovieNightRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(2, 150);
    }
}
