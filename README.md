# Tarea-3---Uso-de-clases-y-objetos
resolucion de la actividad marcada por usted con lo que tiene que llevar :)

# Proyecto: Inventario de productos - Escuela Mengeche

## Datos del integrante

- **Nombre:** Byron Adner Jorge Herrera.
- **Número:** 10.

## Descripción del proyecto

Este proyecto consiste en desarrollar un programa de consola en C# que permite registrar y administrar tres productos de un inventario. El programa solicita el código, nombre, precio y existencia de cada producto. También permite realizar ventas, reabastecer las existencias y consultar la información actualizada de cada producto.

## Entrada

El programa solicita los siguientes datos al usuario:

- Código del producto.
- Nombre del producto.
- Precio del producto.
- Cantidad disponible en existencia.
- Cantidad de unidades que desea vender.
- Cantidad de unidades que desea reabastecer.

## Proceso

1. Se solicitan los datos de tres productos mediante la consola.
2. Se utiliza el método `LeerTexto()` para comprobar que los campos de texto no estén vacíos.
3. El método `LeerNumero()` valida que los datos numéricos sean correctos y cumplan con el mínimo establecido.
4. El método `LeerCodigo()` comprueba que los códigos de los productos no estén repetidos.
5. Se crean tres objetos de la clase `Producto`, utilizando su constructor para inicializar sus datos.
6. La clase `Producto` utiliza atributos privados y propiedades para proteger y validar la información de cada producto.
7. El método `MostrarInformacion()` presenta los datos de cada producto.
8. El método `Vender()` permite reducir la existencia cuando se realiza una venta y comprueba que haya unidades suficientes.
9. El método `reabastecer()` permite aumentar la existencia de un producto.
10. Finalmente, se muestra nuevamente la información de los tres productos para comprobar los cambios realizados.

## Salida

El programa puede mostrar:

- La información de los tres productos registrados.
- Mensajes de error cuando se introducen datos incorrectos.
- Avisos cuando se intenta vender una cantidad superior a la existencia.
- Confirmaciones de las unidades vendidas y reabastecidas.
- La cantidad actualizada de cada producto después de realizar las operaciones.

## Tecnologías utilizadas

- **Lenguaje de programación:** C#.
- **Entorno de desarrollo:** Visual Studio.
- **Plataforma:** .NET.
- **Conceptos utilizados:** Clases, objetos, atributos privados, encapsulamiento, constructores, propiedades, métodos, `if`, `while`, `do-while` y `TryParse()`.

## Capturas de pantalla

### Escenario 1
<img width="410" height="410" alt="Captura de pantalla 2026-12-07 213010" src="https://github.com/user-attachments/assets/dcc506b2-b88e-4c81-b208-5c4e520660a4" />


### Escenario 2

<img width="792" height="260" alt="Captura de pantalla 2026-12-07 213107" src="https://github.com/user-attachments/assets/b7c8d134-3229-4ec4-ae9d-b1243c732176" />

### Escenario 3 
<img width="219" height="245" alt="Captura de pantalla 2026-12-07 213125" src="https://github.com/user-attachments/assets/cb38cb9b-dfe1-4703-b1f4-d70f2904ca8a" />

