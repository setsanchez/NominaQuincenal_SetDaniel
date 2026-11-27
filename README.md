\# Práctica: Nómina Quincenal



\## Datos del Estudiante

\- \*\*Nombre:\*\* Set Daniel Sanchez Javier

\- \*\*Matrícula:\*\* 2026-1508

\- \*\*Asignatura:\*\* Programación Básica

\- \*\*Plataforma:\*\* Windows Forms (.NET C#)



\---



\## Descripción

Aplicación de escritorio desarrollada en C# (Windows Forms) para gestionar y calcular la nómina quincenal de los empleados. El sistema calcula salarios regulares, horas extra con recargo, incentivos de transporte y deducciones de ley (AFP y SFS) para contratos fijos. Además, permite visualizar el registro de empleados y consultar los acumulados generales en un resumen.



\---



\## Datos de Entrada

\- \*\*Nombre del Empleado (`txtEmpleado`):\*\* `TextBox` para el nombre completo del colaborador.

\- \*\*Tipo de Contrato (`rdbFijo` / `rdbTemporal`):\*\* `RadioButton` que determina si aplican deducciones de ley.

\- \*\*Cargo (`cmbCargo`):\*\* `ComboBox` con las opciones \*Auxiliar\*, \*Técnico\*, \*Supervisor\* y \*Gerente\*.

\- \*\*Horas Trabajadas (`txtHoras`):\*\* `TextBox` para la cantidad entera de horas laboradas en la quincena (rango válido: 1 a 120).

\- \*\*Incentivo de Transporte (`chkTransporte`):\*\* `CheckBox` para agregar un bono de RD$ 1,500.00.



\---



\## Lógica de Negocio



\### 1. Validaciones

\- Verificación de campos obligatorios (nombre, contrato, cargo y horas) mediante `MessageBox`.

\- Validación del rango de horas (entre 1 y 120 horas) usando `int.TryParse`.

\- Control para evitar mostrar el resumen si no existen empleados registrados.



\### 2. Cálculo de Salario y Horas Extra

\- \*\*Jornada regular:\*\* Hasta 88 horas quincenales.

\- \*\*Recargo por horas extra:\*\* 35% (`1.35`) sobre las horas que excedan de 88.



\### 3. Deducciones de Ley

Aplican únicamente a empleados con contrato \*\*Fijo\*\* sobre la suma del salario regular y las horas extra (sin incluir el incentivo de transporte):

\- \*\*AFP:\*\* 2.87% (`0.0287`)

\- \*\*SFS:\*\* 3.04% (`0.0304`)



\### 4. Cálculo de Sueldo Neto

```text

Sueldo Neto = (Salario Regular + Salario Extra + Incentivo) - Deducciones

