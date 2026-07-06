# project_ia

Proyecto de práctica para integrar y usar APIs de **Win32** en una app de escritorio con Avalonia, especialmente para manejo de ventana y atajos globales del sistema.

## Shortcuts globales (por defecto)

1. **Ctrl + Alt + M** → Toggle minimizar/restaurar ventana.
2. **Ctrl + Alt + X** → Toggle maximizar/restaurar ventana.
3. **Ctrl + Alt + Q** → Cerrar ventana/aplicación.
4. **Ctrl + Alt + T** → Toggle Always On Top (siempre encima).
5. **Ctrl + Alt + C** → Toggle Click-Through (pasar clics a la ventana de atrás).

## Notas

- Los shortcuts son globales e interceptados a nivel del sistema.
- Son remapeables y se guardan en: `%AppData%\project_ia\hotkeys.json`.
