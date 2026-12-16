# Guía de contribución

## Estándares y herramientas

La referencia de codificación es `.opencode/skills/coding-standards/SKILL.md`.
`.editorconfig` define el perfil compartido y `.gitattributes` define los finales de línea.
El diagnóstico y las limitaciones de la normalización están en
[el informe de MEM-38](docs/code-style-audit.md).

Se necesitan el SDK indicado en `global.json`, Node.js 22.22.0 y Git.
Los proyectos de la aplicación mantienen su destino `net8.0`.
El SDK 10 permite ejecutar el comprobador C# como aplicación de archivo único.

```sh
npm ci --ignore-scripts
dotnet restore src/Membriana.sln
dotnet build src/Membriana.sln --no-restore
npm run check
```

`npm run check` verifica el formato C#, los tipos explícitos, las llaves, la nomenclatura
configurada (incluido el sufijo `Async`), la separación de sentencias, las 100 columnas,
los proveedores web y los finales de línea de los archivos propios. Es una comprobación
de solo lectura.
Los comandos individuales son `check:csharp`, `check:style` y `check:files`.
La misma validación se configura en `.github/workflows/code-style.yml`.
La primera ejecución del comprobador C# restaura su dependencia Roslyn desde NuGet.

## Correcciones de formato

```sh
dotnet format style src/Membriana.sln --diagnostics IDE0008 IDE0011
dotnet format whitespace src/Membriana.sln
dotnet format whitespace tools --folder
npm run format:files
npm run check
```

Al reemplazar `var`, Roslyn puede necesitar varias pasadas porque las nuevas declaraciones
hacen visibles otras inferencias. Repetir la corrección hasta que `check:csharp` pase.
El límite de 100 columnas es una validación independiente: `dotnet format` no lo aplica
automáticamente. Corregir los saltos de forma manual, sin dividir tokens ni alterar valores,
y volver a ejecutar el formateador y las comprobaciones.

`format:files` utiliza TypeScript para JS/MJS, el servicio de lenguaje CSS de VS Code y
`jsonc-parser` para JSON/JSONC. También conserva los finales de línea indicados por Git,
elimina espacios finales en formatos distintos de Markdown y deja un salto final.
No interpreta Razor como HTML ni formatea XML con un proveedor de HTML.

## Convenciones

- Identificadores, archivos y directorios en inglés; comentarios y documentación del código
  en español. Conservar nombres exigidos por frameworks, serialización y contratos externos.
- C#: clases, métodos y propiedades en `PascalCase`, variables locales en `camelCase`, campos
  privados con prefijo `_` y constantes de campo en `PascalCase`.
- Tipos explícitos en C#, salvo tipos anónimos u otras inferencias exigidas por el lenguaje.
  En JavaScript se conserva la inferencia nativa de `const` y `let`.
- C# con Allman; JavaScript con 1TBS. Estructuras de control con llaves y cuerpos multilínea.
- Separar las estructuras de control y sentencias multilínea de sus vecinas con una línea
  vacía; no agregar líneas vacías en los límites de un bloque.
- Máximo de 100 columnas visuales de código, contando tabulaciones en posiciones de cuatro.
- Documentar contratos y comportamientos que no resulten evidentes. Usar `<inheritdoc />`
  cuando la implementación conserve un contrato documentado; evitar documentación redundante
  de constructores de inyección, propiedades automáticas y DTO triviales.
- No cambiar textos visibles, rutas, esquemas de datos, nombres de serialización ni reglas de
  negocio como parte de una corrección de estilo.

### Métodos asincrónicos (MEM-40)

- Usar el sufijo `Async` en métodos que devuelven `Task`, `Task<T>`, `ValueTask`,
  `ValueTask<T>` o `IAsyncEnumerable<T>`, aunque deleguen la operación sin el modificador
  `async`. Aplicarlo por igual a interfaces, implementaciones, métodos base y derivados.
- Esta regla incluye repositorios, unidad de trabajo, servicios, clientes HTTP, helpers
  y métodos auxiliares privados o marcados con `[NonAction]` en controladores.
- Omitir `Async` en las acciones públicas de los controladores API y MVC, tanto sincrónicas
  como asincrónicas. Conservar sus nombres de acción, rutas, verbos HTTP, vistas,
  redirecciones, formularios y referencias textuales; renombrar un cliente no renombra
  el endpoint que consume.
- Los métodos sincrónicos no llevan `Async`. No convertir una operación a asincrónica
  solamente para adecuar su nombre.
- Respetar nombres impuestos por frameworks o dependencias externas: por ejemplo,
  `SendAsync`, `OnActionExecutionAsync`, `InvokeAsync` y los overrides de Identity/EF.
  Una implementación propia de `IIdentityService` no está obligada a conservar los
  nombres anteriores de ese wrapper; sus operaciones asincrónicas sí llevan `Async`.
- En JavaScript, mantener la convención idiomática del lenguaje y los contratos del DOM
  y de las bibliotecas. El sufijo de los métodos C# no se aplica a callbacks ni eventos.

`check:style` inspecciona las declaraciones C# mediante Roslyn y comprueba los tipos de
retorno anteriores, incluso sin `async`, y las acciones de clases terminadas en `Controller`.
Los overrides no destinados a acciones y las implementaciones explícitas de interfaces
quedan exentos del renombramiento automático; revisar manualmente el contrato heredado.
Los aliases de tipos y otros awaitables personalizados requieren revisión manual.

## Perfiles de los editores

VS Code dispone de proveedores explícitos en `.vscode/settings.json`. Para JavaScript,
seleccionar la versión TypeScript del espacio de trabajo, instalada mediante `npm ci`.
Visual Studio y el proveedor C# de VS Code consumen `.editorconfig`.
No confundir **Format Document** con Code Cleanup u organización de imports.

- C#, JavaScript y CSS: tabulaciones de cuatro columnas.
- Razor, HTML, JSON, YAML y proyectos XML: dos espacios.
- C# y archivos administrados por Visual Studio: CRLF en el árbol de trabajo.
- JSON, JavaScript, CSS, Markdown, YAML y configuración multiplataforma: LF.
- Texto propio en UTF-8 sin BOM. Git conserva LF normalizado en el índice.

No se garantiza igualdad entre versiones arbitrarias de extensiones o perfiles personales.
La comprobación directa de **Format Document** de Razor y XML sigue pendiente en el IDE;
consultar el informe antes de dar por verificada esa compatibilidad.

## Archivos excluidos

Las bibliotecas de `src/Mvc/wwwroot/lib/`, `.opencode`, los binarios y el contenido generado
de `bin/`, `obj/` y `node_modules/` no se normalizan.
`package-lock.json` se conserva como lo genera npm y queda fuera del límite de columnas y
de la reescritura de formato; sus hashes y URLs no se fragmentan.
No ejecutar `git add --renormalize .` sin una solicitud de preparación del índice.

No hay proyectos de tests versionados actualmente. `dotnet test` sobre la solución no
representa una ejecución de pruebas cuando no existen proyectos de pruebas.
