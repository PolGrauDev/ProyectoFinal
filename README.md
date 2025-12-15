# ProyectoFinal

## Descripción General

**ProyectoFinal** es una aplicación diseñada para la gestión de usuarios, organizaciones y recetas. Combina componentes front-end y back-end para proporcionar una experiencia integral. Esta documentación técnica detalla el funcionamiento del sistema y las principales características de la aplicación.

---

## Estructura del Proyecto

### 1. Componentes Principales

#### a. **Modelos**
Los modelos definen la estructura de los datos utilizados en la aplicación:

- **Usuario**
  - Estructura de usuario que contiene datos como nombre de usuario, correo electrónico, hash y salt de contraseña, foto de perfil y más.
  - Ejemplo:
    ```csharp
    public partial class Usuario {
        public int IdUsuario { get; set; }
        public string UserName { get; set; }
        public byte[] PasswordHash { get; set; }
        // Otros atributos...
    }
    ```

- **Actividad**
  - Representa eventos o actividades dentro del sistema.
  - Incluye datos como anfitrión, idioma, máximo de participantes, duración, ubicación y más.
  - Ejemplo:
    ```csharp
    public partial class Actividad {
        public int IdActividad { get; set; }
        public string NomActividad { get; set; }
        public string Descripcion { get; set; }
        // Otros atributos...
    }
    ```

- **Recetum (Recetas)**
  - Describe recetas con datos como ingredientes, instrucciones, duración de preparación y país de origen.
  - Ejemplo:
    ```csharp
    public partial class Recetum {
        public int IdReceta { get; set; }
        public string NomReceta { get; set; }
        public string Ingredientes { get; set; }
        public string InstruccionesReceta { get; set; }
    }
    ```

#### b. **Controladores**
Los controladores manejan las operaciones del sistema:

- **AccountController**
  - Gestión de credenciales y manejo de password hashing y verificación.
  - Métodos destacados:
    - `CreatePasswordHash`
    - `VerifyPassword`

- **ActividadController y ChatController**
  - Permiten manejar las actividades y el chat en la aplicación.

#### c. **Interfaz Gráfica de Usuario (Views y JS)**
HTML y JavaScript se utilizan para proporcionar una interfaz de usuario interactiva:
- **search.js**: Implementa la funcionalidad de búsqueda con autocompletado para actividades y usuarios.
- **login-register.js**: Controla la interacción de vistas de registro y login con validaciones locales de datos (como verificar el correo electrónico).

---

## Tecnologías Utilizadas

| **Backend** | **Frontend**            | **Otros**              |
|-------------|-------------------------|------------------------|
| ASP.NET Core| Bootstrap, jQuery       | Bundling y Minificación|
| C#          | CSS personalizadas      |                        |

---

## Funcionamiento Detallado

### Autocompletado
El archivo `search.js` interactúa con el backend mediante la ruta `/Buscar/Autocomplete`, enviando las consultas del usuario. Responde con actividades y usuarios sugeridos.

### Autenticación
El sistema utiliza contraseñas con seguridad:
- **Salting y Hashing**: Implementados en el controlador de cuentas (`AccountController`).
- **Validación Antiforgery**: Se asegura la validez de solicitudes para login.

### Registro y Login
El archivo `login-register.js` coordina las vistas `login-view` y `register-view`, alternando entre ellas según las acciones del usuario. Además, realiza envíos AJAX al servidor para procesar login y registro.

### Gestión de Modelos
Los modelos (`Usuario`, `Actividad`, `Recetum`, etc.) se gestionan en la capa DAL (`Data Access Layer`), que incluye métodos optimizados para la interacción asincrónica.

---

## Instrucciones de Configuración

1. **Requisitos Previos**
   - .NET SDK 6.0 o superior.
   - Base de datos compatible (configurada desde `appsettings.json`).

2. **Instalación**
   - Clonar el repositorio:
     ```
     git clone https://github.com/eantonl/ProyectoFinal.git
     ```
   - Restaurar los paquetes:
     ```
     dotnet restore
     ```

3. **Ejecución**
   - Iniciar el servidor:
     ```
     dotnet run
     ```
   - Acceder a la aplicación en el navegador:
     ```
     http://localhost:5000
     ```

---

## Licenciamiento
Este proyecto está bajo la licencia MIT. Consulte [LICENSE.txt](./LICENSE.txt) para más detalles.

---

## Conclusión

**ProyectoFinal** integra un frontend dinámico con un backend robusto para ofrecer una solución eficiente y ampliable. Es ideal para gestionar usuarios, recetas y actividades de forma segura y flexible.
