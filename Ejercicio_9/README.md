# Ejercicio 9 – WPF TextBlock, Run/Span, Label...

Módulo: Desarrollo de Interfaces (2º DAM). Proyectos WPF en C# (.NET 8).

| Carpeta | Contenido |
|---|---|
| `Ejercicio_1` | Button en negrita con WrapPanel y 3 TextBlock (verde, azul, sin formato) en XAML |
| `Ejercicio_2` | Lo mismo, pero creado todo desde el `.cs` (sin Grid en el XAML) |
| `Ejercicio_3` | Evento bubbling `Button.Click`: botón -> StackPanel |
| `Ejercicio_4` | TextBlock rojo con varias líneas de colores y una palabra en negrita |
| `Ejercicio_5` | TextBlock con hiperenlace |
| `Ejercicio_6` | Lo anterior + icono de ventana (`Resources/icono.ico`) |
| `Ejercicio_7/1_SinCaptura` | Excepción sin controlar (la app se cierra) |
| `Ejercicio_7/2_TryCatch` | Excepción capturada con try/catch en el evento |
| `Ejercicio_7/3_ManejadorGlobal` | Excepción capturada con `DispatcherUnhandledException` en `App` |
| `Ejercicio_8` | Diferencia entre `Run` y `Span` (con Hyperlink) |
| `Ejercicio_9` | `Label` que contiene icono + texto + botón |

## Cómo abrirlo

- Visual Studio: abrir `Ejercicio_9_WPF_TextBlock.sln` y poner como proyecto de inicio el que quieras.
- Terminal (Windows): `dotnet run --project Ejercicio_1`

Requiere Windows con el SDK de .NET 8 (WPF no funciona en Linux/WSL).

El icono de `Ejercicio_6` y `Ejercicio_9` es un ejemplo generado; se puede sustituir por otro conservando el nombre del fichero.
