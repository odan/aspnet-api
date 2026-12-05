namespace Demo.Application.Users.UpdateUser;

using FluentValidation;
using FluentValidation.Results;

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserValidator()
    {
        RuleFor(request => request.FirstName)
            .NotEmpty().WithMessage("Required");
        RuleFor(request => request.LastName)
            .NotEmpty().WithMessage("Required");
        RuleFor(request => request.DateOfBirth)
            .Must(dateOfBirth => dateOfBirth is null || dateOfBirth.Value <= DateTime.UtcNow)
            .WithMessage("Date of birth must be in the past.");
    }

    public Task<ValidationResult> ValidateRequest(UpdateUserRequest command, CancellationToken cancellationToken = default)
    {
        return ValidateAsync(command, cancellationToken);
    }

}
