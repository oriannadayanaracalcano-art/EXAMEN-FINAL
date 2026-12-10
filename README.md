# REGISTRO DE CALIFICACIONES

**Estudiante:** Orianna Dayanara Calcaño Reyes
**Matrícula:** 2025-2695

---

## Descripción del proyecto

Este proyecto consiste en una aplicación de escritorio desarrollada en **C# con Windows Forms**, que permite registrar las calificaciones de los estudiantes y consultar sus resultados académicos.

La aplicación calcula automáticamente el promedio de cada estudiante, indica si aprobó o reprobó y mantiene un resumen general del curso. Además, verifica que la información ingresada sea correcta antes de realizar cada registro.

## Datos de entrada

Para realizar el registro, se solicitan los siguientes datos:

- Matrícula del estudiante.
- Nombre del estudiante.
- Primera calificación.
- Segunda calificación.
- Tercera calificación.

Las calificaciones deben ser valores numéricos comprendidos entre **0 y 100**.

## Proceso

Al ingresar la información, el programa comprueba que los campos estén completos y que los datos cumplan con las condiciones establecidas. Si encuentra algún dato incorrecto, muestra una indicación para que pueda ser corregido.

Cuando la información es válida, calcula el promedio de las tres calificaciones mediante la siguiente operación:

```
Promedio = (Nota 1 + Nota 2 + Nota 3) / 3
```

A partir del resultado, determina la condición académica del estudiante:

- **Aprobado:** promedio igual o superior a 70.
- **Reprobado:** promedio menor de 70.

Después de cada registro, actualiza las cantidades de estudiantes aprobados y reprobados, el promedio general del curso y la calificación promedio más alta. También permite limpiar los campos para registrar a otro estudiante sin perder los resultados acumulados.

## Salida

El formulario presenta el promedio y el estado correspondiente a cada estudiante. Asimismo, permite consultar un resumen general con la cantidad de aprobados, la cantidad de reprobados, el promedio del curso y el promedio mayor.

Al completar la prueba con los tres estudiantes indicados, se obtuvieron los siguientes resultados:

| Resultado                  | Valor |
|----------------------------|-------|
| Estudiantes aprobados      | 2     |
| Estudiantes reprobados     | 1     |
| Promedio general del curso | 76.67 |
| Promedio mayor             | 90.00 |

## Capturas de pantalla

Las imágenes del funcionamiento de la aplicación se encuentran en la carpeta `imagenes`.

### Imagen 1. Registro del primer estudiante

![Registro del primer estudiante](imagenes/img%201...png)

Se muestra el registro de Ana Gómez, quien obtuvo un promedio de 90.00. Como su resultado es superior a 70, el sistema indica que está aprobada. También se observa la actualización del contador de aprobados.

### Imagen 2. Registro del segundo estudiante

![Registro del segundo estudiante](imagenes/img%202...png)

En esta captura aparece el registro de Luis Peña, cuyo promedio fue de 65.00. Debido a que no alcanza la calificación mínima requerida, el sistema lo identifica como reprobado y presenta una advertencia.

### Imagen 3. Registro del tercer estudiante y resumen del curso

![Registro del tercer estudiante y resumen del curso](imagenes/img%203...png)

Se presenta el registro de Carla Díaz, quien obtuvo un promedio de 75.00 y fue aprobada. Además, se muestra el resumen final del curso con los resultados de los tres estudiantes registrados.
