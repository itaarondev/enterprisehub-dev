using Microsoft.AspNetCore.Identity;

namespace EnterpriseHub.Infrastructure.Identity
{
    public sealed class ApplicationUser : IdentityUser<Guid>
    {
        public Guid OrganizationId { get; set; }
    }
}

/*
 Es public porque en el paso 6 los endpoints de Auth de Api usarán SignInManager<ApplicationUser>. 
 Tiene setter público porque no es una entidad de dominio: el seeder lo asigna al crear el usuario.


la clase por defecto para representar a un usuario es IdentityUser. Si no hicieras nada, 
Identity te crearía una tabla de usuarios con las columnas básicas (Email, PasswordHash, PhoneNumber, etc.)
El problema es que tu proyecto es multi-tenant. 
Tú necesitas saber a qué organización pertenece cada usuario (para el filtro de Tenant y para el claim OrganizationId). 
La clase IdentityUser por defecto no tiene una propiedad OrganizationId.

*/