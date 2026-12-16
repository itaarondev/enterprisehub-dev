using ArchUnitNET.Loader; // carga los ensamblados (DLLs) para analizarlos
using ArchUnitNET.xUnitV3; // integración con xUnit v3; aquí vive el método .Check(Architecture)
using EnterpriseHub.Domain.Shipments;
using EnterpriseHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Reflection; // para el tipo Assembly.
using static ArchUnitNET.Fluent.ArchRuleDefinition; // importa estáticamente la clase ArchRuleDefinition, que contiene los métodos Types() y Classes(). Gracias a esto puedes escribir Types().That()... sin prefijo.

namespace EnterpriseHub.UnitTests.Architecture
{
    public sealed class LayerDependencyTests
    {
        // Ensamblados de cada capa (anclas)
        // Cada capa es un proyecto → un ensamblado (.dll).
        // En vez de escribir el nombre como string ("EnterpriseHub.Domain"), se usa typeof(UnTipo).Assembly
        private static readonly Assembly DomainAssembly = typeof(Shipment).Assembly; // (tipo del dominio).
        private static readonly Assembly ApplicationAssembly = typeof(EnterpriseHub.Application.DependencyInjection).Assembly; // (clase de registro DI de esa capa).
        private static readonly Assembly InfrastructureAssembly = typeof(AppDbContext).Assembly;
        private static readonly Assembly ApiAssembly = typeof(Program).Assembly;
        private static readonly Assembly EfCoreAssembly = typeof(DbContext).Assembly;


        // ArchLoader carga los ensamblados y construye un modelo de todos los tipos y sus dependencias.
        // Es la parte costosa (reflexión sobre todas las DLLs), por eso se hace una sola vez en un campo static readonly, no dentro de cada test.
        // ArchUnitNET.Domain.Architecture se escribe con nombre completo porque el namespace de esta clase (EnterpriseHub.UnitTests.Architecture) también se llama Architecture y habría colisión.
        private static readonly ArchUnitNET.Domain.Architecture Architecture = new ArchLoader()
            .LoadAssemblies(DomainAssembly, ApplicationAssembly, InfrastructureAssembly, ApiAssembly, EfCoreAssembly) // Carga ensamblados y crea el modelo Architecture
            .Build();

        // Prueba de cordura: si una capa prohibida no estuviera cargada, las reglas pasarían siempre.
        // Si por algún motivo un ensamblado no se cargara (ruta mal, referencia rota), las reglas de dependencia "pasarían siempre" porque no habría tipos que analizar. Esta prueba asegura que hay tipos en cada capa prohibida.
        [Fact]
        public void Architecture_ForbiddenLayers_AreLoaded()
        {
            // Types().That().ResideInAssembly(...): selecciona todos los tipos que viven en ese ensamblado.
            // .GetObjects(Architecture): obtiene la lista concreta de tipos del modelo.
            // Assert.NotEmpty(...): falla si la lista está vacía.
            Assert.NotEmpty(Types().That().ResideInAssembly(ApplicationAssembly).GetObjects(Architecture));
            Assert.NotEmpty(Types().That().ResideInAssembly(InfrastructureAssembly).GetObjects(Architecture));
            Assert.NotEmpty(Types().That().ResideInAssembly(ApiAssembly).GetObjects(Architecture));
            Assert.NotEmpty(Types().That().ResideInAssembly(EfCoreAssembly).GetObjects(Architecture));
        }

        // Domain no depende de otras capas ni de EF Core
        [Fact]
        public void Domain_ShouldNotDependOn_OtherLayersOrEfCore()
        {
            // .Because("..."): documenta la intención y aparece en el mensaje de error si la regla falla.
            // .Check(Architecture): ejecuta la regla contra el modelo. Si falla, el mensaje enumera cada tipo y cada dependencia que la viola.
            Types().That().ResideInAssembly(DomainAssembly) // Filtra tipos por ensamblado (la capa)
                .Should().NotDependOnAny(Types().That().ResideInAssembly( // no depender de esos tipos
                    ApplicationAssembly, InfrastructureAssembly, ApiAssembly, EfCoreAssembly))
                .Because("el dominio no conoce casos de uso, persistencia ni HTTP")
                .Check(Architecture);
        }

        // Application no depende de Infrastructure ni Api
        [Fact]
        public void Application_ShouldNotDependOn_InfrastructureOrApi()
        {
            Types().That().ResideInAssembly(ApplicationAssembly)
                .Should().NotDependOnAny(Types().That().ResideInAssembly(InfrastructureAssembly, ApiAssembly))
                .Because("Application define abstracciones; Infrastructure y Api las implementan y las componen")
                .Check(Architecture);
        }
    }
}

/*
 Esta clase LayerDependencyTests es una prueba de arquitectura (architecture test). 
No prueba reglas de negocio como las anteriores, sino que verifica automáticamente que las capas del proyecto respeten las dependencias permitidas. 
Es como un "linter" de arquitectura que falla si alguien rompe las reglas de diseño.
 */