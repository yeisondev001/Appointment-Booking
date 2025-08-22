
!!Atencion Este proyecto fue echo en solitario de la mano de Yeison Gregori Rojas Henriquez 20241822



INTRODUCCIÓN

El Sistema de Reserva de Citas es una aplicación desarrollada en C# y ASP.NET Core bajo el enfoque de Arquitectura Onion, cuyo propósito principal es proporcionar a los usuarios una plataforma moderna, segura y eficiente para gestionar citas en línea.
Este proyecto surge como respuesta a la necesidad de muchas instituciones y empresas de contar con un sistema digital que permita organizar de manera ágil y confiable la programación de citas, evitando problemas frecuentes como pérdida de información, duplicidad de horarios o gestión manual poco eficiente.
La aplicación implementa funcionalidades clave como el registro de usuarios, autenticación segura y gestión completa de citas (creación, consulta, modificación y cancelación). Su diseño se basa en los principios de arquitectura limpia (Clean Architecture), garantizando una clara separación de responsabilidades entre capas, lo que la hace fácilmente escalable y mantenible a largo plazo.
Para la persistencia de datos, el sistema utiliza SQL Server como gestor de base de datos, junto con Entity Framework Core como ORM, lo que asegura un acceso a los datos robusto, optimizado y seguro. Además, la arquitectura modular del proyecto permite la incorporación futura de funcionalidades adicionales, tales como notificaciones automáticas, integración con calendarios externos o un panel de administración avanzado.
En resumen, este proyecto no solo brinda una solución tecnológica eficiente para la gestión de citas, sino que también constituye un ejemplo práctico de cómo aplicar la Arquitectura Onion en un escenario real de desarrollo de software empresarial con .NET y SQL Server.




OBJETIVO GENERAL

Desarrollar un sistema de gestión de citas en línea utilizando C# con ASP.NET Core y SQL Server, basado en la arquitectura Onion, que permita a los usuarios registrarse, iniciar sesión y administrar sus citas de manera sencilla, segura y eficiente.
Objetivos Específicos
1.	Implementar un módulo de usuarios que permita el registro, autenticación y validación de credenciales con almacenamiento seguro de contraseñas.
2.	Desarrollar un módulo de gestión de citas que permita a los usuarios crear, consultar, modificar y cancelar citas en el sistema.
3.	Aplicar la arquitectura Onion, asegurando una clara separación de responsabilidades entre las capas: Dominio, Aplicación, Infraestructura y Presentación.
4.	Diseñar la base de datos en SQL Server, garantizando integridad, consistencia y seguridad en el almacenamiento de la información.
5.	Integrar Entity Framework Core como ORM para facilitar la comunicación entre la aplicación y la base de datos.
6.	Garantizar mantenibilidad y escalabilidad, dejando la base lista para futuras mejoras como notificaciones, reportes y panel de administración.
7.	Proporcionar una API RESTful que permita la interacción con clientes externos o una futura interfaz web más avanzada


 DESCRIPCIÓN GENERAL DEL PROYECTO

Este proyecto implementa un sistema de reserva de citas utilizando C# con una arquitectura Onion (cebolla), que organiza el código en capas concéntricas con dependencias que apuntan hacia el centro (dominio).
Capas de la Arquitectura

1. Capa de Dominio (Núcleo Central)
Responsabilidad: Contiene las entidades y interfaces fundamentales del negocio.
Componentes identificados:
•	Entidades:
o	Cita.cs: Representa una cita/reserva en el sistema
o	Configuracion.cs: Almacena configuraciones del sistema
o	LogEntry.cs: Registra entradas de log para auditoría
o	Slot.cs: Define los horarios disponibles para citas
o	Usuario.cs: Maneja la información de usuarios del sistema
•	Interfaces (contratos del dominio):
•	     ICitaRepository.cs
o	Métodos típicos: Define operaciones específicas para la gestión de citas
•	IConfiguracionRepository.cs
o	Métodos típicos: Define operaciones para acceso a configuraciones
•	IGenericRepository.cs (Interfaz base)
o	Métodos típicos: Define operaciones CRUD genéricas
•	ISlotRepository.cs
	Métodos típicos: Define operaciones para gestión de slots horarios
•	IUsuarioRepository.cs
o	Métodos típicos: Define operaciones para gestión de usuarios
2. Capa de Aplicación
Responsabilidad: Orquesta el flujo de trabajo entre la interfaz de usuario y el dominio.
Componentes identificados:
•	DTOs (Data Transfer Objects):
o	ConfigDto.cs: Transferencia de configuraciones
o	LoginDto.cs: Datos para autenticación
o	RegistroDto.cs: Datos para registro de usuarios
o	ReservaRequestDto.cs: Solicitud de reserva de cita
o	SlotDto.cs: Transferencia de información de horarios
•	Interfaces de Servicios:
o	IAppLogger.cs: Contrato para logging
o	IAuthService.cs: Contrato para autenticación
o	IConfiguracionService.cs: Contrato para gestión de configuraciones
o	IEmailService.cs: Contrato para servicio de correos
o	IReservationService.cs: Contrato para gestión de reservas
•	Servicios de Aplicación:
o	AuthService.cs: Implementación de autenticación
o	ConfiguracionService.cs: Implementación de gestión de configuraciones
o	ReservationService.cs: Implementación de gestión de reservas
3. Capa de Infraestructura
Responsabilidad: Implementa concerns técnicos y acceso a recursos externos.
Componentes identificados:
•	Persistencia: Acceso a base de datos
•	Servicios de Infraestructura:
o	AppLogger.cs: Implementación concreta de logging
o	TokenService.cs: Servicio para manejo de tokens JWT
4. Capa de Presentación (Web API)
Responsabilidad: Expone endpoints HTTP y maneja requests/responses.
Componentes identificados:
•	Controladores:
o	AuthController.cs: Endpoints para autenticación
o	ConfigController.cs: Endpoints para configuración
o	ReservationsController.cs: Endpoints para reservas
o	SlotsController.cs: Endpoints para gestión de horarios
•	Configuración:
o	appsettings.json: Configuración de la aplicación
o	Program.cs: Punto de entrada y configuración de servicios
o	Proyecto Final.http: Archivo para pruebas de endpoints





FLUJO DE DEPENDENCIAS
La arquitectura sigue el principio de dependencia donde:
•	La capa de dominio no depende de ninguna otra capa
•	La capa de aplicación depende solo del dominio
•	La capa de infraestructura depende del dominio y aplicación
•	La capa de presentación depende de la aplicación y infraestructura
Ventajas de esta Estructura
•	Mantenibilidad: Cambios en una capa no afectan necesariamente a otras
•	Testabilidad: Facilita pruebas unitarias y de integración
•	Escalabilidad: Componentes bien definidos permiten crecimiento ordenado
•	Separación de concerns: Cada capa tiene responsabilidades específicas
Esta arquitectura asegura que el núcleo del negocio (dominio) permanezca estable y aislado de cambios en frameworks o tecnologías específicas.


PATRONES DE DISEÑO UTILIZADOS 

----PATRON DE DISEÑO SINGLETON IMPLEMENTADO EN EL lOGGIN-------

Justificación del uso del Singleton en un Log

Un solo punto de escritura
El log sirve para registrar mensajes de error, advertencias o información del sistema.
Si cada clase creara su propio objeto de log, existirían múltiples archivos o salidas, y sería difícil rastrear los eventos.
Con Singleton, todos escriben en el mismo lugar.

Consistencia en el registro
Garantiza que todos los mensajes se guarden con el mismo formato (fecha, hora, tipo de error).
Esto facilita leer los registros y depurar problemas.

Uso eficiente de recursos
El log suele escribir en un archivo o en la consola, lo cual es costoso en recursos.
Con Singleton se evita crear muchas instancias innecesarias y se centraliza el acceso.

Acceso global y controlado
Cualquier parte del programa puede usar el log sin necesidad de pasar referencias de objetos.
Solo se llama a Logger.Instance, y ya se puede escribir un mensaje. 

