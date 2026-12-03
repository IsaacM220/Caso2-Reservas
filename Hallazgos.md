# Hallazgos 

Se encontró que cualquier usuario identificado puede entrar a la lista Admin de reservas escribiendo el URL.

Se encontró que un usuario podía ver o cancelar reservas de otras personas cambiando el número (id) en el URL
Ahora el servicio solo lo permite al dueño o al administrador de cada reserva verlas.

Se encontró que al crear una reserva el formulario podía enviar el correo de otro usuario y la reserva quedaba a nombre de esa persona.
Ahora el formulario usa un modelo propio (NuevaReservaVm) sin ese campo y el correo siempre se toma de la sesión.

Se encontró que al iniciar sesión se guardaba la contraseña en texto plano en el log.
Ahora solo se registra el correo del intento.

Se encontró que las contraseñas de los usuarios de demostración estaban escritas en appsettings.json.
Se quitaron de ese archivo y se leen solo de User Secrets

Se encontró que la cookie de sesión tenía HttpOnly desactivado, así que un script en la página podía leerla y robar la sesión.
Ahora la cookie es HttpOnly.

Se encontró que la página de errores con detalles técnicos (stack trace) se mostraba siempre, también en producción.
Ahora solo se muestra en Development; en los demás entornos se muestra la página de error genérica.

Se encontró que el repositorio de reservas estaba registrado como Transient, así que cada vez se creaba una lista vacía nueva y las reservas se perdían.
Ahora está registrado como Singleton, igual que los otros repositorios.

Se encontró que el controlador de reservas usaba los repositorios directamente y tenía la lógica de crear reservas, saltándose la capa Flujo.
Ahora el controlador solo usa el servicio, y la creación de reservas está en ServicioReservas.Crear (con NuevaReservaDto).

Se encontró que la revisión de choques de horario solo miraba si la hora de inicio caía dentro de otra reserva, y no detectaba una reserva que empieza antes y termina dentro o después de otra.
Ahora dos reservas chocan si una empieza antes de que la otra termine y termina después de que la otra empiece.

Se encontró que al crear una reserva no se validaba nada: se podía poner un fin antes del inicio, reservar en el pasado, reservar una sala inactiva o inexistente, y no se revisaban los datos del formulario.
Ahora se revisa el formulario (ModelState) y el servicio valida que el fin sea después del inicio, que no sea en el pasado y que la sala exista y esté activa.