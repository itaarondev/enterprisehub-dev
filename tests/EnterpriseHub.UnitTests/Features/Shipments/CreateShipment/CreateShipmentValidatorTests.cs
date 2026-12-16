using EnterpriseHub.Application.Features.Shipments.CreateShipment;
using EnterpriseHub.UnitTests.Common;
using FluentValidation.TestHelper; // Uso FluentValidation.TestHelper, que viene dentro del paquete FluentValidation (ya lo trae Application), así que no añade dependencias

namespace EnterpriseHub.UnitTests.Features.Shipments.CreateShipment
{
    public sealed class CreateShipmentValidatorTests
    {
        private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

        // CreateShipmentValidator es una clase de la capa Application que valida los datos de entrada de un comando
        // TimeProvider es una abstracción de .NET para obtener la hora actual (en vez de usar DateTimeOffset.UtcNow directamente)
        // permite controlar el tiempo en las pruebas.
        private readonly CreateShipmentValidator _validator = new(new FixedTimeProvider(Now));

        // CreateShipmentCommand es un record (por eso admite with).
        // ValidCommand() crea un comando válido que se usa como base.
        // Luego, en cada prueba, se clona cambiando solo lo necesario con la expresión with:
        private static CreateShipmentCommand ValidCommand() =>
            new("Lavadoras", "Planta Monterrey", "CEDIS Toluca", Now.AddDays(1));

        // Un comando válido no debe producir errores.
        [Fact]
        public void Validate_ValidCommand_HasNoErrors()
        {
            var result = _validator.TestValidate(ValidCommand());

            result.ShouldNotHaveAnyValidationErrors();
        }

        // Con Description, Origin y Destination vacíos o solo espacios, deben aparecer errores en los tres campos.
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_EmptyTexts_HasErrors(string text)
        {
            var command = ValidCommand() with { Description = text, Origin = text, Destination = text };

            // Ejecuta el validador sobre el comando y devuelve un TestValidationResult con los errores encontrados.
            // Es un atajo de FluentValidation para no tener que llamar a Validate() y mirar la lista de errores manualmente.
            var result = _validator.TestValidate(command);

            // Comprueba que hay al menos un error asociado a la propiedad Description.
            // Usa una expresión lambda (c => c.Description) en lugar de un string, lo que da seguridad de tipos: si renombras la propiedad, el compilador te avisa.
            result.ShouldHaveValidationErrorFor(c => c.Description);
            result.ShouldHaveValidationErrorFor(c => c.Origin);
            result.ShouldHaveValidationErrorFor(c => c.Destination);
        }

        // Debe fallar porque la longitud máxima es 200.
        [Fact]
        public void Validate_TextsLongerThan200_HasErrors()
        {
            var text = new string('a', 201); // new string('a', 201) crea una cadena de 201 caracteres 'a'
            var command = ValidCommand() with { Description = text, Origin = text, Destination = text };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Description);
            result.ShouldHaveValidationErrorFor(c => c.Origin);
            result.ShouldHaveValidationErrorFor(c => c.Destination);
        }

        // Igual pero con 200 caracteres: debe ser válido.
        [Fact]
        public void Validate_TextsOf200_HasNoErrors()
        {
            var text = new string('a', 200);
            var command = ValidCommand() with { Description = text, Origin = text, Destination = text };

            var result = _validator.TestValidate(command);

            // Comprueba que no hay ningún error de validación.
            result.ShouldNotHaveAnyValidationErrors();
        }

        // 0 = exactamente "ahora": la regla es GreaterThan, así que tampoco es válida.
        // ScheduledDeliveryAt en el pasado (-60 min) o exactamente ahora (0) debe fallar con el mensaje exacto.
        [Theory]
        [InlineData(-60)] // es una fila de datos
        [InlineData(0)] // xUnit ejecuta el método una vez por cada [InlineData], pasando el valor como parámetro text
        public void Validate_DeliveryNotInFuture_HasError(int minutesFromNow)
        {
            var command = ValidCommand() with { ScheduledDeliveryAt = Now.AddMinutes(minutesFromNow) };

            var result = _validator.TestValidate(command);

            // Encadena una comprobación extra: el error debe tener exactamente ese mensaje.
            // Es útil para verificar no solo que falla, sino que falla por la razón correcta.
            result.ShouldHaveValidationErrorFor(c => c.ScheduledDeliveryAt)
                .WithErrorMessage("La fecha de entrega debe estar en el futuro.");
        }
    }
}
