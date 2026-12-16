namespace EnterpriseHub.UnitTests.Common
{
    // Reloj congelado: el validador ve siempre la misma "hora actual".
    internal sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}

/*
 probar las reglas de FluentValidation de forma aislada, controlar el reloj con un TimeProvider propio y probar los valores límite.
  FixedTimeProvider: como el validador recibe TimeProvider por constructor (decisión del Módulo 2), 
  basta con heredar y sobrescribir GetUtcNow(). Sin reloj fijo, una prueba de «fecha en el futuro» depende de la hora en que se ejecuta y puede fallar al azar.
 
 */