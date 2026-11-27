# nomina_quicenal
practica numero 2 de prog.basica

 Nómina Quincenal

 Datos del estudiante

- **Nombre:** Marlon de la Cruz
- **Matrícula:** 2024-2910
- **Docente:** Gamaliel Reyes
- **Asignatura:** Programación Básica
- **Universidad:** Universidad Central del Este (UCE)

 Descripción del programa

Este proyecto consiste en una aplicación de escritorio
desarrollada en C# utilizando Windows Forms, que permite
registrar empleados y calcular su pago quincenal según
su cargo, tipo de contrato y horas trabajadas.

El programa también calcula las horas extras, el incentivo
de transporte y las deducciones correspondientes.

Datos de entrada

- Nombre del empleado.
- Tipo de contrato (Fijo o Temporal).
- Cargo del empleado.
- Horas trabajadas en la quincena.
- Incentivo de transporte.

 Proceso

El programa realiza las siguientes operaciones:

- Valida los datos ingresados.
- Calcula el salario regular hasta 88 horas.
- Calcula las horas extras con un 35% adicional.
- Agrega RD$1,500 de transporte cuando corresponde.
- Calcula el salario bruto.
- Aplica las deducciones de AFP (2.87%) y SFS (3.04%)
  a los empleados fijos, sin incluir el transporte.
- Calcula el salario neto.
- Registra los empleados y acumula los resultados.

 Datos de salida

- Información de los empleados registrados.
- Salario neto de cada empleado.
- Cantidad de empleados registrados.
- Total de salario bruto.
- Total de deducciones.
- Total de salario neto.

 Funciones de los botones

- **Registrar empleado:** calcula y registra el pago.
- **Mostrar resumen:** presenta los totales de la nómina.
- **Limpiar:** restablece el formulario y los acumuladores.
- **Salir:** cierra la aplicación.

 Tecnologías utilizadas

- Lenguaje C#.
- Windows Forms.
- Visual Studio Community.
- .NET 10.

 Captura de pantalla

 Programa en ejecución

![Nómina Quincenal](capturas/nomina.png)
