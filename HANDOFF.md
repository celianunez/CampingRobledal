# HANDOFF — Camping El Robledal
Actualizado el 30 de noviembre de 2026 · rama claude/camping-robledal-fases-0-1-uximej

## Objetivo
Revisar el posible fallo del calendario (`VentanaDisponibilidad`) y completar las pruebas manuales b–h pedidas por Adam.

## Hecho (verificado)
- `dotnet build CampingRobledal.sln`: 0 errores y 0 advertencias.
- Calendario: se repitió con ratón real la secuencia Parcela 6 → Ver disponibilidad → clic en R de Parcela 1 → Parcela 2 día 4 → Parcela 6 día 1. El borde negro y el texto «Parcela 6 · entrada 01/07/2027…» aparecen bien. No es un fallo del código (ver «Decisiones»).
- Pruebas con ratón y teclado sobre la app real (control del escritorio), todas OK: g (reserva R-0009 de Ana Ruiz, días 1–3 de Parcela 6 pasan a R y sale en Reservas), h (el formulario recibe Parcela 3 y 02/12–04/12/2026), e (Cancelar conserva «Prueba», Guardar y salir no cierra y muestra errores, Salir sin guardar no crea nada), f (R-0001 conserva 610000000), c (Cancelar → sigue Confirmada; confirmar → Anulada tachada), d (Lucía Prieto Vega → De baja), b (Parcela 10 desaparece).
- Corregido y vuelto a probar: la barra de estado decía «Parcela Parcela 10 eliminada» (también en bungalows) y, sin alojamiento elegido, Ocupantes = 1 salía como error.

## En curso
Nada.

## Siguiente paso (exacto)
Fase 5: repaso de tooltips, integración en develop, prueba en otro equipo, merge a main y etiqueta hito2.

## Datos del entorno
WPF, Windows, .NET 8 (SDK en `C:\Users\adamm\.dotnet\dotnet.exe`). Usuario de prueba: celia.

## Decisiones tomadas
- Calendario: la lógica de `Celda_Click`/`EstaSeleccionada` es correcta; recrear las celdas dentro de `MouseLeftButtonDown` no rompe nada. Lo más probable es que el borde no se viera en una captura reducida (3 px negros sobre verde oscuro) o que el clic cayera en el hueco de 2 px entre celdas (el `Grid` no tiene fondo, así que ese clic no llega a ninguna celda). No se tocó el código.
- Detalle observado, sin cambiar: al hacer clic en un día no libre con una selección ya hecha, el texto muestra el aviso pero la selección y «Reservar» siguen activos.

## No hacer / trampas conocidas
Cerrar la app antes de compilar: si está abierta, el .exe queda bloqueado y la compilación falla.

## Preguntas abiertas para Adam
¿Quieres que el aviso de día no libre borre la selección anterior o que vuelva a mostrar el resumen de la selección?

## Cómo verificar
Compilar y repetir los flujos b–h desde la app (los datos se reinician al abrirla).
