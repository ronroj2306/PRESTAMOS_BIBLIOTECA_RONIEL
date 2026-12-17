# PRESTAMOS_BIBLIOTECA_RONIEL
Caso 3 
Nombre: Roniel Jimenez Santana 
Matrícula: 2025-3663
Asignatura: Programacion basica – Universidad Central del Este (UCE)
Descripción
Aplicación de escritorio (Windows Forms, C#) que registra el préstamo de un libro en una biblioteca y cobra la mora cuando el libro se entrega tarde. Todo funciona en un solo formulario (`frmPrestamos`) y usa `DateTimePicker`, `ErrorProvider` y `MessageBox`.

Reglas del negocio
Fecha límite = fecha del préstamo + días del préstamo.
Mora = RD$25 por cada día de retraso.
La mora cobrada se guarda en un acumulador.

Datos de entrada
Control	Dato	Validación (ErrorProvider)
`txtEstudiante`	Nombre del estudiante	Error si está vacío o tiene números o símbolos
`txtCodigo`	Código del libro	Error si no tiene 4 dígitos
`txtTitulo`	Título del libro	Error si está vacío
`dtpFecha`	Fecha del préstamo	—
`txtDias`	Días de préstamo	Error si no es un entero entre 1 y 15
`dtpDevolucion`	Fecha de devolución	Error si es anterior a la fecha del préstamo

Proceso
Prestar: valida los campos, calcula y muestra la fecha límite y bloquea los datos del préstamo.
Devolver: verifica que exista un préstamo, valida la fecha de devolución, pide confirmación (Sí/No), calcula los días de retraso y la mora, la suma al acumulador y desbloquea los campos.
Salir: pregunta con Sí/No antes de cerrar la aplicación.
Fórmulas:
```
fechaLimite  = fechaPrestamo + dias
diasRetraso  = max(0, fechaDevolucion - fechaLimite)
mora         = diasRetraso * 25
moraAcumulada += mora
```
Mensajes de alerta (MessageBox)
Tipo	Cuándo aparece
Error	Hay campos inválidos
Warning	Devolver sin un préstamo registrado, o entregar con retraso
Question (Sí/No)	Confirmar la devolución y confirmar la salida
Information	Días de retraso y mora a pagar
Salida
Caso de prueba: el 01/12/2026 se presta a Marta López el libro 1001, Lógica, por 3 días.
Fecha límite: 04/12/2026
Devuelto el 08/12/2026: 4 días de retraso, mora RD$ 100.00

Capturas

<img width="1320" height="736" alt="image" src="https://github.com/user-attachments/assets/3833fdf2-07ed-467c-8fc7-c0e27a4678d1" />

<img width="1320" height="736" alt="image" src="https://github.com/user-attachments/assets/e1743338-e5ad-41c1-b61a-313a078ebabd" />

<img width="1320" height="736" alt="image" src="https://github.com/user-attachments/assets/8a562f71-8c9a-4d2e-adb3-c45f791013fb" />

<img width="1320" height="736" alt="image" src="https://github.com/user-attachments/assets/19a4bd78-b977-492f-a310-3aa0eae20109" />

