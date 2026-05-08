using FluentValidation;
using SoporteIA.Application.DTOs;

namespace SoporteIA.Application.Validators
{
    public class CrearUsuarioValidator : AbstractValidator<CrearUsuarioDto>
    {
        public CrearUsuarioValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio")
                .EmailAddress().WithMessage("El email no tiene un formato válido");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria")
                .MinimumLength(8).WithMessage("La contraseña debe tener mínimo 8 caracteres")
                .Matches("[A-Z]").WithMessage("La contraseña debe tener al menos una mayúscula")
                .Matches("[0-9]").WithMessage("La contraseña debe tener al menos un número");

            RuleFor(x => x.Departamento)
                .NotEmpty().WithMessage("El departamento es obligatorio");

            RuleFor(x => x.Rol)
                .NotEmpty().WithMessage("El rol es obligatorio")
                .Must(r => new[] { "Administrador", "JefeDepartamento", "Agente" }.Contains(r))
                .WithMessage("El rol debe ser Administrador, JefeDepartamento o Agente");

            RuleFor(x => x.DiasHabiles)
                .NotEmpty().WithMessage("Debe especificar al menos un día hábil");
        }
    }
}