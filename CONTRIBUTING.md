# Contribution Guide

&nbsp;
All contributions that follow the conventions below will be welcome.

## Nomenclature

- Local variables: `camelCase`
- Classes, attributes, methods and class files: `PascalCase`

## Style

### Language

- The project files and structure must be in English.
- The code must be in English.
- Database tables and attributes must be in English.

### Comments

- Comments may be in Spanish.
- Comments that refer to a single line of code must be inline, placed to the right of the line in question.
- Comments referring to a block of code should be placed above the block, separated from the code by a blank line before and after the comment.

### Blank Lines, Indentation, and Spaces

- Follow `.editorconfig` for indentation: tabs with a visual width of 4 spaces by default; JSON, YAML and HTML use 2 spaces, and Markdown uses 4 spaces.
- Leave a space after a comma or before a parenthesis, unless it's the parenthesis of a function, which should be immediately adjacent to the function name.
- Always leave a blank line before and after a flow control structure (if, for, while, etc.).
- Leave a blank line after a closing brace, unless it's between successive closing braces or before `else` blocks.
- Do not leave blank lines or spaces after an opening brace or before a closing brace.

### Braces

- Align all braces with their respective block braces.
- Lines containing braces should contain only braces.
- Use braces even in single-line `if` or constructors.

### Encoding and Line Endings

- `.editorconfig` and `.gitattributes` are the sources of truth for file encoding, indentation and line endings. Editors and AI agents must respect both files.
- Save project text files as UTF-8 without BOM. Do not change encoding or line endings arbitrarily, and never introduce mixed line endings.
- Use CRLF in the working tree for C#, Razor, .NET project/solution files and Windows command scripts. Use LF for other text files, including JSON, Markdown, YAML, CSS, JavaScript and shell scripts.
- Git stores normalized project text as LF in the index, including files checked out as CRLF. Repository attributes take precedence over personal `core.autocrlf` settings; no global Git configuration change is required.
- Preserve the original bytes of third-party libraries under `src/Mvc/wwwroot/lib/` and binary assets. Do not normalize or reformat those files.
- Keep normalization separate from functional changes. When deliberately applying a new line-ending policy, review `git add --renormalize .` and its staged diff before committing; this command changes the index and should only be run when staging is intended.
