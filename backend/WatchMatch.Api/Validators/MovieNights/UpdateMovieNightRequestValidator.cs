using FluentValidation;
using WatchMatch.Api.DTOs.MovieNights;

namespace WatchMatch.Api.Validators.MovieNights;

public class UpdateMovieNightRequestValidator : AbstractValidator<UpdateMovieNightRequest>
{
    public UpdateMovieNightRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(2, 150);
    }
}
