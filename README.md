\# Práctica: Nómina Quincenal



\## Datos del Estudiante



\- Nombre: Set Daniel Sanchez Javier

\- Matrícula: 2026-1508

\- Asignatura: Programación Básica

\- Plataforma: Windows Forms (.NET C#)



\## Descripción Breve



Aplicación de escritorio desarrollada en C# (Windows Forms) para gestionar y calcular la nómina quincenal de los empleados. El sistema calcula salarios regulares, horas extra con recargo, incentivos de transporte y deducciones de ley (AFP y SFS) para contratos fijos. Además, permite visualizar el registro de empleados y reunir los acumulados generales en un resumen global.



\## Datos de Entrada



\- Nombre del Empleado: TextBox (txtEmpleado). Nombre completo del colaborador.

\- Tipo de Contrato: RadioButton (rdbFijo, rdbTemporal). Determina si aplican deducciones de ley.

\- Cargo: ComboBox (cmbCargo). Auxiliar, Técnico, Supervisor y Gerente.

\- Horas Trabajadas: TextBox (txtHoras). Cantidad entera de horas laboradas en la quincena (de 1 a 120).

\- Incentivo de Transporte: CheckBox (chkTransporte). Agrega un bono fijo de RD$ 1,500.00.



\## Lógica de Negocio y Procesamiento



\### 1. Validaciones de Seguridad



\- Verificación de campos obligatorios (nombre, contrato, cargo y horas) mediante MessageBox.

\- Validación del rango de horas (de 1 a 120) utilizando int.TryParse.

\- Control para evitar que se muestre el resumen si aún no hay empleados registrados.



\### 2. Cálculo de Salario y Horas Extra



\- Jornada regular: hasta 88 horas quincenales.

\- Recargo por horas extra: 35% adicional (factor 1.35) sobre el valor de cada hora que pase de las 88.



\### 3. Deducciones de Ley



Aplican únicamente a empleados con contrato fijo. Se calculan sobre la suma del salario regular y las horas extra, sin incluir el incentivo de transporte.



\- AFP (Administradora de Fondos de Pensiones): 2.87% (0.0287)

\- SFS (Seguro Familiar de Salud): 3.04% (0.0304)



\### 4. Fórmula de Sueldo Neto



Sueldo Neto = (Salario Regular + Salario Extra + Incentivo) - Deducciones



\### 5. Acumuladores Generales



\- Conteo total de empleados registrados.

\- Suma acumulada de Sueldo Bruto, Deducciones y Sueldo Neto.



\## Datos de Salida



\- Nómina Registrada: el control ListBox (lstNomina) muestra cada empleado ingresado con el siguiente formato:



```text

Nombre - Cargo - RD$ SueldoNeto

```



