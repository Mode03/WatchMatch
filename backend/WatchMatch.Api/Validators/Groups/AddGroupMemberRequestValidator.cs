using FluentValidation;
using WatchMatch.Api.DTOs.Groups;

namespace WatchMatch.Api.Validators.Groups;

public class AddGroupMemberRequestValidator : AbstractValidator<AddGroupMemberRequest>
{
    public AddGroupMemberRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
    }
}
