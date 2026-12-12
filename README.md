# AytoCaceres - Buscador de Datos de Contacto

## Descripción
Esta herramienta permite buscar y mostrar los datos de contacto y las personas de referencia del Ayuntamiento de Cáceres. Está compuesta por dos versiones:

- **Versión Windows (.NET)**: Una aplicación en C# que se ejecuta en el framework .NET
- **Versión Linux (Java)**: Una aplicación Java que se ejecuta en cualquier sistema Linux con JDK instalado

## Versiones Disponibles

### .NET (Windows)
Proyecto en C# utilizando .NET 10.0. Ejecutar con:
```
cd dotnet/AytoCaceresWindows
dotnet run
```

### Java (Linux)
Proyecto en Java. Compilar y ejecutar:
```
cd java/AytoCaceresLinux
javac AytoCaceresLinux.java
java AytoCaceresLinux
```

## Funcionalidades
- Muestra nombres de personas de referencia
- Muestra puestos dentro del ayuntamiento
- Proporciona direcciones de email
- Muestra números de teléfono
- Datos simulados para demostración (para uso real integrar con APIs oficiales)

## Idiomas Soportados
Las guías didácticas están disponibles en los siguientes idiomas:
- [Español](Guia_espanol.md)
- [English](README_english.md)
- [Euskera](README_euskera.md)
- [Bable](README_bable.md)

## Licencia
MIT

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`dotnet/AytoCaceresWindows/AytoCaceresWindows.csproj`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-aytocaceres.cmd` / `windows/paginas-amarillas-aytocaceres.ps1`, o el proyecto .NET: `dotnet/AytoCaceresWindows/AytoCaceresWindows.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-aytocaceres.ps1 --list` · `windows\paginas-amarillas-aytocaceres.cmd` |
| Android (APK) | `android/paginas-amarillas-aytocaceres.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-aytocaceres.sh` | `bash termux/paginas-amarillas-aytocaceres.sh --install` · `bash termux/paginas-amarillas-aytocaceres.sh --list` · `bash termux/paginas-amarillas-aytocaceres.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas_amarillas_aytocaceres · GitLab: https://gitlab.com/BENDER_5000/paginas_amarillas_aytocaceres
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
