# Solución de problemas

Problemas habituales y sus soluciones. Muchas de las entradas provienen de preguntas e informes de errores en el [rastreador de incidencias de GitHub](https://github.com/seto77/ReciPro/issues).

> **La mayoría de los problemas se resuelven simplemente actualizando a la [versión más reciente](https://github.com/seto77/ReciPro/releases/latest).**

---

## Inicio y arranque

### Síntoma: El proceso se está ejecutando, pero no aparece ninguna ventana

**Causa**: La ventana se abrió fuera de la pantalla, normalmente tras cambiar de monitor o de escala de pantalla. (Incidencias [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Solución**:

1. Abra el **Administrador de tareas**.
2. Busque **ReciPro** en la lista de procesos.
3. Haga clic derecho sobre él y elija **Maximizar**.

La ventana se traerá a su pantalla principal. **Cambiar a**, **Traer al frente** y **Minimizar** *no* ayudan.

### Síntoma: ReciPro no se inicia, se bloquea o se cuelga al arrancar

**Causa**: Lo más frecuente es que falle la inicialización de OpenGL, o que un valor de los ajustes esté dañado.

**Solución** (pruebe en orden):

1. **Desactivar OpenGL**: mantenga pulsada la tecla **Ctrl** mientras inicia ReciPro.
2. **Restablecer los ajustes**: si ReciPro se inicia, elija **Opciones ▸ Restablecer configuración del registro al salir (efectivo tras reiniciar)** y reinicie; las macros registradas se conservan. Si no se inicia, elimine la clave `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` en el editor del registro. **Esto también elimina las macros registradas.**
3. **Reinstalación limpia**: desinstale ReciPro, elimine las siguientes carpetas si existen (`<user>` es el nombre de su cuenta) y vuelva a instalar:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Actualice** a la versión más reciente.

Si nada de esto ayuda, [abra una incidencia](https://github.com/seto77/ReciPro/issues) con los datos de su PC (CPU, GPU, versión de Windows).

---

## Problemas de OpenGL

### Síntoma: Pantalla negra o bloqueo al arrancar

**Causa**: GPU incompatible o entorno de escritorio remoto.

**Solución**:

- Para desactivar OpenGL solo en este inicio, mantenga pulsada **Ctrl** al iniciar ReciPro.
- Para desactivarlo de forma permanente, marque **Opciones ▸ Desactivar todo el renderizado OpenGL (requiere reinicio)** y reinicie ReciPro.

Mientras OpenGL está desactivado, los botones **Visor de estructura** y **Geometría de rotación** no están disponibles, y no se muestran los ejes 3D de la ventana principal ni las vistas 3D de las demás ventanas.

### Síntoma: Una GPU integrada o antigua (Intel/AMD) no renderiza

**Solución**: Actualice ReciPro y los controladores de su GPU a las versiones más recientes. (Incidencia [#2](https://github.com/seto77/ReciPro/issues/2))

### Síntoma: Mala calidad de renderizado

**Solución**: Actualice los controladores de su GPU. El mínimo es OpenGL 1.3; se recomienda una GPU dedicada compatible con OpenGL 4.3 (véase [Requisitos del sistema](index.md)).

---

## .NET Runtime

### Síntoma: La aplicación no se inicia

**Causa**: El **.NET Desktop Runtime 11.0** requerido no está instalado (cuando ReciPro se instaló con el MSI). (Incidencias [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Solución**: Descárguelo e instálelo desde <https://dotnet.microsoft.com/download/dotnet/11.0> (elija el **Desktop Runtime**, x64 para la mayoría de los PC).

---

## Instalación

### Síntoma: Instalar o desinstalar sin derechos de administrador

**Nota**: No se requieren derechos de administrador. Los accesos directos y los archivos por usuario se colocan en sus propias carpetas de usuario (p. ej. `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` y el Escritorio). (Incidencia [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Visualización y diseño

### Síntoma: Los botones o paneles aparecen cortados / ocultos, o el diseño parece roto

**Solución**: Actualice a la versión más reciente. (Incidencias [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

Si alguna ventana sigue mostrándose mal, lo siguiente puede hacer visibles los controles ocultos. Informe de ello en [Issues](https://github.com/seto77/ReciPro/issues) e indique el nombre de la ventana y la escala de pantalla que utiliza.

- Establezca la **escala de pantalla de Windows al 100 %**.
- **Cambie el tamaño de la ventana** (p. ej. redúzcala verticalmente).

---

## Cálculos dinámicos

### Síntoma: Muy lento o sin memoria

**Causa**: Demasiadas ondas de Bloch o una imagen demasiado grande.

**Solución**:

- En STEM con **Matriz común**, ponga **Resolución angular** en **Auto** y desmarque **Calcular mapas EDX** si no necesita los mapas. Compruebe también que el semiángulo de convergencia, el ángulo exterior del detector y el espesor de la muestra no sean mayores de lo necesario
- En STEM con **Por dirección** o en HRTEM, reduzca **Ondas** (empiece con pocas ondas y use el número a partir del cual la imagen o las intensidades dejan de cambiar; en STEM pueden hacer falta más de 1000)
- En las simulaciones STEM, reduzca el número de píxeles en **Tamaño (An×Al)**.
- Cierre otras aplicaciones que consuman mucha memoria

### Síntoma: La imagen HAADF-STEM está negra

**Causa**: Los factores de temperatura atómicos (B) están establecidos en cero.

**Solución**: La intensidad TDS requiere factores de temperatura distintos de cero. Introduzca valores conocidos (p. ej., de la bibliografía). Si los valores son desconocidos, puede usarse B ≈ 0.5 Å² para un cálculo de prueba.

---

## Simulador de difracción {#diffraction-simulator}

### Síntoma: El patrón de difracción está en blanco / no se dibuja nada

**Causa**: Normalmente la vista está demasiado ampliada, o la energía de la onda incidente está fuera de rango. (Incidencia [#3](https://github.com/seto77/ReciPro/issues/3))

**Solución**:

- **Haga clic derecho** en el área de dibujo principal, o gire la rueda del ratón hacia usted, para alejar el zoom (véase [21. Atajos de teclado y ratón](21-shortcuts.md)).
- Compruebe la energía de la onda incidente en el panel **Fuente de ondas** de la derecha: rayos X ≈ 1–100 keV, electrones ≈ 10–1000 keV son valores adecuados.

---

## Entrada/salida de archivos

### Síntoma: El archivo CIF no se carga

**Solución**:

- Compruebe que el archivo CIF esté bien formado (algunas extensiones CIF no estándar pueden no ser compatibles)
- Intente arrastrar y soltar el archivo sobre el área de **Información del cristal**

### Síntoma: El archivo dm3/dm4 no se carga, o aparece "unable to cast … 'System.Single' to 'System.Double'"

**Solución**: Actualice a la versión más reciente. Si un archivo sigue sin cargarse, [envíelo](https://github.com/seto77/ReciPro/issues) para que se pueda añadir compatibilidad. (Incidencia [#15](https://github.com/seto77/ReciPro/issues/15))

### Síntoma: El archivo dm3/dm4 muestra una escala incorrecta

**Solución**: ReciPro lee la calibración de los metadatos incrustados. Verifíquela en Digital Micrograph; si es incorrecta, establezca manualmente el tamaño de píxel y, si hace falta, la longitud de cámara en el panel de óptica.

---

## Preguntas frecuentes

### ¿Existe una versión para Mac (o Linux)? {#mac-linux}

No existe una versión oficial para Mac ni para Linux. ReciPro depende del **.NET Desktop Runtime**, que actualmente solo se ejecuta en Windows. (Incidencia [#12](https://github.com/seto77/ReciPro/issues/12))

Como vía no oficial, se ha informado de que el **ZIP portable win-x64** ([página de versiones](https://github.com/seto77/ReciPro/releases/latest)) se ejecuta en macOS (Apple Silicon) usando el envoltorio de Wine **Sikarugir** combinado con el controlador OpenGL **Mesa3D**, sin necesidad de licencia de Windows ni máquina virtual. Una guía de configuración publicada por un usuario está disponible en <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. Esta configuración no está oficialmente soportada ni completamente verificada.

**Corrección de los símbolos distorsionados (Å, superíndices, flechas):** Las fuentes de Windows que ReciPro usa normalmente faltan en el entorno de Wine. Una vez instaladas las fuentes siguientes, ReciPro las usa automáticamente.

1. Descargue **DejaVu Sans** / **DejaVu Serif** y, para la interfaz en japonés, **Noto Sans CJK JP** (o **Noto Sans JP**).
2. Copie los archivos `.ttf`/`.otf` en la carpeta de fuentes del prefijo de Wine (`…/drive_c/windows/Fonts/` dentro del envoltorio Sikarugir) y reinicie ReciPro. (`winetricks` también puede instalar algunas de estas.)

**Limitaciones y perspectivas:**

- El ZIP **win-arm64** **no** se ejecuta en los Mac, ni siquiera en Apple Silicon: las compilaciones actuales de Wine para macOS ejecutan los binarios de Windows x86_64 a través de Rosetta 2.
- Apple está retirando gradualmente Rosetta 2. macOS 27 (otoño de 2026) se ha anunciado como la última versión con soporte completo de Rosetta 2, por lo que se espera que esta vía deje de funcionar a partir de macOS 28 (otoño de 2027).

### ¿Funciona ReciPro en Windows on ARM (ARM64)? {#windows-on-arm}

Sí, hay dos vías:

- **Paquete nativo ARM64 (experimental, recomendado)**: el paquete portable `ReciPro-v.X_arm64.zip` se publica en la [página de versiones](https://github.com/seto77/ReciPro/releases/latest). Extráigalo en una carpeta donde el usuario tenga permiso de escritura y ejecute `ReciPro.exe` (el .NET Runtime está incluido). Si Windows bloquea el ZIP descargado, haga clic derecho en él → **Propiedades** → marque **Desbloquear** → **OK**, *antes* de extraer (o ejecute `Unblock-File .\ReciPro-*arm64.zip` en PowerShell). Los detalles están en el archivo `README-PORTABLE.txt` incluido.
- **Paquete x64 bajo emulación**: el instalador MSI habitual (requiere la versión x64 de .NET Desktop Runtime) y el ZIP portable win-x64 (runtime incluido) también se ejecutan. Los cálculos pesados son más lentos que con la compilación nativa. (Incidencia [#47](https://github.com/seto77/ReciPro/issues/47))

Notas sobre el paquete nativo ARM64:

- En casos de validación representativos, los cálculos dinámicos coincidieron con la compilación x64 dentro de la tolerancia de coma flotante.
- Las vistas 3D son notablemente más lentas que en un PC con un controlador OpenGL nativo, porque Windows on ARM proporciona OpenGL solo a través de una capa de traducción a Direct3D 12. En el Visor de estructura, deje **Modo de transparencia** en la opción predeterminada **Approximate (Z depth sorting, OpenGL 4.1+)**; **High quality (per-pixel linked list, OpenGL 4.3+)** resulta especialmente lenta.
- Si las vistas 3D no se inician, instale el "OpenCL, OpenGL, and Vulkan Compatibility Pack" desde la Microsoft Store.

---

## Informar de errores

Informe de los problemas en <https://github.com/seto77/ReciPro/issues> con el número de versión de ReciPro, los pasos para reproducir el problema y cualquier mensaje de error o captura de pantalla.
