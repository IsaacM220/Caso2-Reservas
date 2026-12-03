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