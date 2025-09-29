# NotasPromedios

Tarea de Programación Estructurada creada por el equipo NullException.

Este repositorio contiene una solución .NET con dos aplicaciones de consola enfocadas en el manejo de notas y promedios usando estructuras y operaciones básicas (colecciones, validaciones, ordenamientos, promedios, tablas en consola, etc.).

## Proyectos incluidos

### 1) NotasPorAlumno
Gestión de notas por alumno (cada asignatura tiene 3 cortes: C1, C2, C3).

- Registrar o editar asignaturas para un alumno con sus 3 cortes.
- Mostrar un resumen por alumno (tabla por asignatura con promedio por fila).
- Calcular promedios por corte (C1/C2/C3) considerando todas sus asignaturas.
- Ver todas las notas del alumno ordenadas de menor a mayor.
- Eliminar una asignatura específica o borrar por completo a un alumno.
- Presentación con colores y tablas ASCII para mejorar la lectura.

Estructura de datos (en memoria):
- "Alumno" -> ("Asignatura" -> [C1, C2, C3])

Ruta: `NotasPorAlumno/`

### 2) NotasPorAsignatura
Gestión de notas por asignatura con registros anónimos (no se guardan nombres de alumno).

- Registrar conjuntos de 3 cortes (C1, C2, C3) por asignatura.
- Mostrar un resumen por asignatura (tabla con promedio por registro y métricas globales).
- Calcular promedios por corte globales (C1/C2/C3) considerando todas las asignaturas.
- Ver todas las notas globales ordenadas de menor a mayor.
- Eliminar un registro específico por asignatura o reiniciar todo.
- Presentación con colores y tablas ASCII para mejor lectura.

Estructura de datos (en memoria):
- "Asignatura" -> lista de registros, cada registro es un arreglo [C1, C2, C3]

Ruta: `NotasPorAsignatura/`

## Requisitos
- .NET SDK 8.0 o superior

## Ejecución (opcional)
Puedes compilar la solución completa o ejecutar cada proyecto por separado.

- Compilar la solución: `dotnet build NotasPromedios.sln`
- Ejecutar NotasPorAlumno: `dotnet run --project .\\NotasPorAlumno\\NotasPorAlumno.csproj`
- Ejecutar NotasPorAsignatura: `dotnet run --project .\\NotasPorAsignatura\\NotasPorAsignatura.csproj`

## Créditos
Equipo: NullException
