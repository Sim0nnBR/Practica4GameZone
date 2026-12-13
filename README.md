# 🎮 GameZone - Práctica 4

## Descripción

GameZone es una aplicación de escritorio desarrollada en C# y WPF para la asignatura de Desarrollo de Interfaces de 2º DAM.

La aplicación permite consultar un catálogo de videojuegos, añadirlos al carrito y realizar diferentes acciones mediante comandos de voz.

## Funcionalidades

- Inicio de sesión y registro de usuarios.
- Conexión con una base de datos MySQL.
- Bloqueo temporal de 30 segundos tras tres intentos fallidos.
- Catálogo de videojuegos.
- Componente reutilizable TarjetaJuego.
- Carrito de compra con contador y precio total.
- Reconocimiento de voz y respuestas por voz.
- Interfaz con un diseño moderno y oscuro.

## Tecnologías utilizadas

- C#
- WPF
- Visual Studio
- MySQL
- MySql.Data
- System.Speech

## Instalación

1. Descargar o clonar el repositorio.
2. Importar el archivo gamezone.sql en MySQL Workbench.
3. Configurar la contraseña de MySQL desde CMD:

   `setx GAMEZONE_DB_PASSWORD "TU_CONTRASEÑA"`

4. Abrir la solución en Visual Studio.
5. Restaurar los paquetes NuGet.
6. Ejecutar el proyecto Practica4GameZone.
7. Crear una cuenta para acceder a la aplicación.

## Comandos de voz

- Comprar uno, dos, tres, cuatro, cinco o seis.
- Eliminar uno, dos, tres, cuatro, cinco o seis.
- Abrir cesta.
- Cerrar cesta.
- Vaciar carrito.
- Consultar precio.
- Consultar cantidad.
- Mostrar ayuda.

## Autor

Simón Blanco Rodríguez

- Curso: 2º DAM
- Centro: IES Barajas
- Asignatura: Desarrollo de Interfaces
- Curso académico: 2026/2027
