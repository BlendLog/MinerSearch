# Miner Search

[Русский](README.ru.md) | [English](README.md) | [Chinese](README.cn.md) | Español

Este programa está diseñado para encontrar y destruir mineros ocultos.
Es una herramienta auxiliar para buscar archivos, directorios, procesos, etc. sospechosos, y NO es un antivirus.

> [!CAUTION]
> ### El antivirus puede tratar erróneamente esta aplicación como malware. Por favor, no crees issues sobre esto.

## ¡Las noticias de actualización ahora están en Telegram!
## https://t.me/MinerSearch_blog
## ⬇ [Descargar la última versión](https://github.com/BlendLog/MinerSearch/releases/latest)
### Se requiere NET Framework 4.8

![GitHub Downloads (all assets, latest release)](https://img.shields.io/github/downloads/BlendLog/MinerSearch/latest/total?logoColor=AA00F0&color=Navy)

> [!CAUTION]
> ### Windows 7 está obsoleto. El desarrollo de MinerSearch para este SO ha sido descontinuado.

Versión v1.5.0.0

- Interfaz completamente nueva: ventana principal con las secciones Escaneo, Resultados, Cuarentena, Configuración y Acerca de
- Tres modos de escaneo: rápido, completo y selectivo; el modo selectivo permite configurar etapas, profundidad, carpeta y opciones adicionales
- Progreso por etapas con el objeto actual, contadores de amenazas en vivo y un botón Detener que finaliza el escaneo correctamente
- Revisión de amenazas desconocidas dentro de la ventana principal: acciones por elemento, continuar con las recomendadas u omitir todo
- Cuarentena en la ventana principal: archivos, tareas programadas, servicios y entradas del registro con restauración y eliminación
- Configuración (idioma, estadísticas, decisiones automáticas, EULA) y una página Acerca de con el ID del dispositivo
- Botón de reinicio en Resultados cuando algunos objetos se eliminarán después de reiniciar
- Mejorada la detección de secuestro de componentes COM
- Añadido el análisis del contenido de scripts de PowerShell lanzados por tareas programadas
- Ampliadas las comprobaciones de inicio automático, tareas programadas y servicios: menos omisiones cuando el malware se hace pasar por componentes del sistema
- Actualizadas las listas de directorios y archivos maliciosos conocidos
- Mejorada la comprobación de ejecutables y firmas digitales, incluidas compilaciones no estándar
- Mayor fiabilidad de la limpieza: cierre de procesos que bloquean archivos con protección de procesos críticos, restablecimiento de permisos y eliminación tras reiniciar
- Menos falsos positivos en servicios y tareas programadas legítimos
- Estados correctos para objetos omitidos y neutralizados en la tabla de resultados
- Un registro por escaneo; antes de enviarlo se eliminan las rutas de perfil y los nombres de cuenta

--------------------------------------------

## Cómo usar

Descomprime completamente el archivo con el programa en una carpeta separada y ejecuta MinerSearch.exe. Para aprovechar todas las funciones se requieren permisos de administrador.

La ventana principal tiene cinco secciones: Escaneo, Resultados, Cuarentena, Configuración y Acerca de. En la página Escaneo hay tres modos: rápido, completo (todas las unidades locales) y selectivo, donde puedes elegir la carpeta, la profundidad y las etapas del escaneo. Durante el escaneo se muestran la etapa actual, el objeto actual y los contadores de amenazas; el botón Detener interrumpe el escaneo y finaliza correctamente los procesos ya suspendidos.

Si se encuentran amenazas desconocidas, en la misma ventana se abre la página Revisión de amenazas. Para cada elemento puedes elegir una acción (Curar, Cuarentena, Eliminar, Terminar, Deshabilitar, Omitir) o establecer una única acción para todos. «Aplicar» ejecuta las acciones seleccionadas, «Continuar con las recomendadas» restaura las acciones de los analizadores y «Omitir todo» deja los objetos sin cambios. La aceptación automática de decisiones puede activarse en Configuración o con el parámetro -norev.

La página Resultados muestra el resumen y la lista de objetos; desde allí puedes abrir el registro, la carpeta de informes y la cuarentena y, si es necesario, reiniciar el equipo. En Cuarentena se guardan archivos, tareas programadas, servicios y entradas del registro: se pueden restaurar (los archivos a su ubicación original o a una carpeta elegida) o eliminar. La página Acerca de muestra la versión y el ID del dispositivo.

----------------
¿Cómo cambiar el idioma en la aplicación?

Abre Configuración y elige el idioma en la lista «Idioma de la interfaz». La elección se guarda en el archivo language.cfg junto al ejecutable; el archivo también se puede editar manualmente (RU o EN).

----------------

La aplicación también admite parámetros de inicio adicionales (listados a continuación). Para usarlos, debes:
1) Ejecutar la línea de comandos (cmd) como administrador
2) Mantener Shift y hacer clic derecho sobre la aplicación - seleccionar "Copiar como ruta"
3) Pegar la ruta en la línea de comandos y añadir los parámetros necesarios* después de un espacio

Parámetros de inicio adicionales (normalmente no requeridos):

| Opción corta | Opción larga | Descripción |
|:---|:---|:---|
| `-h` | `--help` | Mostrar este mensaje de ayuda |
| `-a` | `--accept-eula` | Aceptar el Acuerdo de Licencia de Usuario Final (EULA) |
| `-nl` | `--no-logs` | No escribir registros en un archivo |
| `-nwmi` | `--no-scan-wmi` | No comprobar la integridad de WMI y/o las suscripciones a eventos |
| `-nr` | `--no-runtime` | No escanear procesos (solo directorios, archivos, claves del registro, etc.) |
| `-nse` | `--no-services` | Omitir el escaneo de servicios |
| `-nst` | `--no-scan-tasks` | Omitir el escaneo de tareas del programador |
| `-nsu` | `--no-scan-users` | Omitir el escaneo de perfiles de usuario |
| `-nss` | `--no-signature-scan` | Omitir el escaneo de firmas de archivos |
| `-nsr` | `--no-scan-registry` | Omitir el escaneo del registro del sistema |
| `-nrc` | `--no-rootkit-check` | No comprobar la presencia de rootkits |
| `-nch` | `--no-check-hosts` | Omitir la comprobación del archivo hosts |
| `-nfw` | `--no-firewall` | Omitir el escaneo de reglas de firewall |
| `-nfs` | `--no-file-system` | Omitir el escaneo de directorios y archivos de todo el sistema |
| `-nshs` | `--no-shell-startup` | Omitir el escaneo de directorios de inicio automático |
| `-cm` | `--console-mode` | Activar el modo consola sin cuadros de diálogo |
| `-p` | `--pause` | Pausar antes de la limpieza |
| `-ret` | `--remove-empty-tasks` | Eliminar la tarea del Programador de tareas si su archivo de aplicación no existe |
| `-so` | `--scan-only` | Mostrar objetos maliciosos o sospechosos, pero no realizar tratamiento |
| `-fs` | `--full-scan` | Añadir todas las demás unidades locales para el escaneo de firmas |
| `-f` | `--force` | Se usa para suprimir las solicitudes de confirmación de funciones potencialmente peligrosas |
| `-s` | `--select` | Escanear solo el directorio seleccionado, incluidos los subdirectorios |
| `-s=` | `--select= <ruta>` | Igual que `--select (-s)`. Donde `<ruta>` especifica la ruta del directorio a escanear |
| `-si` | `--silent` | Activa el modo silencioso (en segundo plano) sin cuadros de diálogo. La aplicación pasa a modo segundo plano, los mensajes no se muestran, pero siguen escribiéndose en el registro. Incompatible con los parámetros `--select` o `--winpemode`. |
| `-d=` | `--depth=<num>` | Donde `<num>` es el nivel máximo de profundidad de búsqueda. Ejemplo de uso: `-d=5` (por defecto es 8, máximo 16) |
| `-v` | `--verbose` | Muestra información detallada sobre los procesos en la consola y también desactiva el filtro de líneas con archivos no reconocidos como maliciosos. Puede aumentar el tamaño del archivo de registro. |
| `-w` | `--winpemode` | Inicia el escaneo en modo WinPE (sin escanear procesos, registro, reglas de firewall, servicios, tareas del programador) |
| `-q` | `--open-quarantine` | Abrir la sección Cuarentena de la ventana principal (lista en consola con `-cm`) |
| `-res=` | `--restore= <lista>` | Restaurar elementos (archivos, tareas, servicios, entradas del registro) de la cuarentena en modo consola (p. ej., `-res= 1,2,3`). Requiere `-f`. Usa `-q -cm` para ver la lista. |
| `-del=` | `--delete= <lista>` | Eliminar elementos de la cuarentena en modo consola (p. ej., `-del= 1,2,3`). Usa `-q -cm` para ver la lista. |
| `-norev` | `--no-review-interact` | Omitir la página de Revisión de amenazas; las acciones recomendadas se aplican automáticamente a las amenazas desconocidas |

* No necesariamente en orden estricto
----------------------------

Símbolos en los registros

| Indicador | Descripción |
|-----------|----------|
|    [!] | Advertencia menor |
|   [!!] | Advertencia a la que vale la pena prestar atención |
|  [!!!] | Amenaza detectada |
| [!!!!] | Rootkit detectado |
|  [Reg] | Escaneando clave(s) del registro |
|    [+] | Finalización exitosa de la acción (tratamiento, eliminación, etc.) |
|    [x] | Error |
|  [xxx] | Error crítico: por ejemplo, al ejecutarse en un sandbox |
|    [#] | Estado |
|    [.] | Descripción |
|    [_] | Desbloqueando directorio y eliminando si está vacío |
|    [i] | Información |
|    [$] | Tiempo transcurrido del escaneo |

----------------------------

## Capturas de pantalla
Tres modos de escaneo y selección de etapas
<img width="1400" height="900" alt="escaneo" src="https://github.com/user-attachments/assets/a497bb6d-ef8d-426e-b059-7ea6e701cd54" />

Resultados del escaneo: objetos encontrados y neutralizados
<img width="1400" height="900" alt="resultados" src="https://github.com/user-attachments/assets/b3bc0b72-8981-42fd-823d-53487092006c" />
