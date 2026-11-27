\# 📋 Práctica: Nómina Quincenal



\## Datos del Estudiante

\* \*\*Nombre:\*\* Set Daniel Sanchez Javier

\* \*\*Matrícula:\*\* 2026-1508

\* \*\*Asignatura:\*\* Programación Básica

\* \*\*Plataforma:\*\* Windows Forms (.NET C#)



\---



\## 📝 Descripción Breve

Aplicación de escritorio desarrollada en \*\*C# (Windows Forms)\*\* para gestionar y calcular la nómina quincenal de los empleados. El sistema calcula salarios regulares, horas extra con recargo, incentivos de transporte y deducciones de ley (AFP y SFS) para contratos fijos. Además, permite visualizar el registro de empleados e integrar acumulados generales en un resumen global.



\---



\## 📥 Datos de Entrada



| Campo | Control | Descripción / Valores Válidos |

| :--- | :--- | :--- |

| \*\*Nombre del Empleado\*\* | `TextBox` (`txtEmpleado`) | Nombre completo del colaborador. |

| \*\*Tipo de Contrato\*\* | `RadioButton` (`rdbFijo` / `rdbTemporal`) | Determina si aplican deducciones de ley. |

| \*\*Cargo\*\* | `ComboBox` (`cmbCargo`) | \*Auxiliar\*, \*Técnico\*, \*Supervisor\* y \*Gerente\*. |

| \*\*Horas Trabajadas\*\* | `TextBox` (`txtHoras`) | Cantidad entera de horas laboradas en la quincena (rango: `1` a `120`). |

| \*\*Incentivo de Transporte\*\* | `CheckBox` (`chkTransporte`) | Agrega un bono fijo de \*\*RD$ 1,500.00\*\*. |



\---



\## ⚙️ Lógica de Negocio y Procesamiento



\### 1. Validaciones de Seguridad

\* Verificación de campos obligatorios (nombre, contrato, cargo y horas) mediante `MessageBox`.

\* Validación del rango de horas (`1` a `120` horas) utilizando `int.TryParse`.

\* Control preventivo para evitar mostrar el resumen si aún no existen empleados registrados.



\### 2. Cálculo de Salario y Horas Extra

\* \*\*Jornada regular:\*\* Hasta `88` horas quincenales.

\* \*\*Recargo por horas extra:\*\* `35%` (`1.35`) adicional sobre el valor de cada hora que exceda las 88 horas.



\### 3. Deducciones de Ley

> \*\*Nota:\*\* Aplican únicamente a empleados con contrato \*\*Fijo\*\*, calculadas sobre la suma del salario regular y las horas extra (excluyendo el incentivo de transporte).



\* \*\*AFP (Administradora de Fondos de Pensiones):\*\* `2.87%` (`0.0287`)

\* \*\*SFS (Seguro Familiar de Salud):\*\* `3.04%` (`0.0304`)



\### 4. Fórmula de Sueldo Neto



$$\\text{Sueldo Neto} = (\\text{Salario Regular} + \\text{Salario Extra} + \\text{Incentivo}) - \\text{Deducciones}$$



\### 5. Acumuladores Generales

\* Conteo total de empleados registrados.

\* Suma acumulada de \*\*Sueldo Bruto\*\*, \*\*Deducciones\*\* y \*\*Sueldo Neto\*\*.



\---



\## 📤 Datos de Salida



\* \*\*Nómina Registrada:\*\* El control `ListBox` (`lstNomina`) muestra cada empleado ingresado con el formato:

&#x20; ```text

&#x20; Nombre · Cargo · RD$ SueldoNeto

