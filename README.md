# sistema-gestion-aeropuerto-cs-POO

Proyecto académico de Programación Orientada a Objetos desarrollado en **C#** (contexto estudiante de la UNAJ — *Analista en Programación* / *Ingeniería Informática*). Simula la carga de vuelos en un aeropuerto, la venta de pasajes con control de cupo, el cálculo de estadísticas, un recorrido recursivo y el ordenamiento de vuelos por disponibilidad.

## Estructura del proyecto

- `Pasajero.cs`: entidad con datos personales, asiento, precio abonado y consulta de importe.
- `Vuelo.cs`: gestión de atributos del vuelo y colección de pasajeros (alta, baja, listado, conteo y búsqueda por DNI).
- `Aeropuerto.cs`: administración de vuelos (ABM, búsqueda por código y ordenamiento por burbuja según cupo libre).
- `Program.cs`: flujo interactivo por consola, estadísticas (porcentaje hacia Nueva York y vuelos con escala) y filtro recursivo (`MenorA10H`).

## Conceptos aplicados

- Encapsulamiento, constructores, propiedades y composición entre clases.
- Colecciones (`ArrayList`).
- Búsqueda lineal, ordenamiento por burbuja y recursividad con caso base.

## Próximas mejoras (iteración v2)

- Sobrescribir `ToString()` en `Pasajero` y `Vuelo` para imprimir registros legibles.
- Migrar de `ArrayList` a `List<T>` con tipado fuerte.
- Incorporar validaciones de entrada (`TryParse`) y manejo de excepciones.
- Desacoplar `Console.WriteLine` de las clases de dominio (`Pasajero` / `Aeropuerto`).
