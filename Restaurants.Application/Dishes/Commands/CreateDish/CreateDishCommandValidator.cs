using FluentValidation;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(dish => dish.Price)
         .GreaterThan(0)
         .WithMessage("Price must be greater than 0.");


        RuleFor(dish => dish.KiloCalories)
                   .GreaterThan(0)
            .WithMessage("KiloCalories must be greater than 0 if provided.");

    }
}