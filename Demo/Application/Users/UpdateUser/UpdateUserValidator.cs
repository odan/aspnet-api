namespace Demo.Application.Users.UpdateUser;

using FluentValidation;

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

    public async Task Validate(UpdateUserRequest command, CancellationToken ct = default)
    {
        var validationResult = await ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
    }

}
