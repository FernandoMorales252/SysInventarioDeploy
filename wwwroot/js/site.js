let storedNotifications = JSON.parse(localStorage.getItem('notificaciones')) || [];

function mostrarNotificacion(mensaje) {
    const notificationBadge = document.getElementById('notificationBadge');
    const notificationMessage = document.getElementById('notificationMessage');

    // Muestra las notificaciones guardadas
    function mostrarNotificacionesGuardadas() {
        notificationMessage.innerHTML = storedNotifications.length
            ? storedNotifications.map((n, index) =>
                `<div id="notificacion-${index}" class="notificacion-item new-notification">
                    <p>${n}</p>
                    <button class="btn-Modal trash" onclick="eliminarNotificacion(${index})">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>`).join('')
            : "No tienes notificaciones.";

        // Añadir efecto de entrada a las nuevas notificaciones
        anime({
            targets: '.new-notification',
            translateY: [-20, 0],  // Desplazamiento inicial de 20px hacia arriba
            opacity: [0, 1],       // Empieza desde 0 de opacidad
            duration: 800,
            easing: 'easeOutExpo',
            delay: anime.stagger(100) // Diferencia entre elementos si hay varios
        });

        // Remueve la clase después de la animación
        document.querySelectorAll('.new-notification').forEach(el => {
            el.classList.remove('new-notification');
        });
    }

    // Actualiza el icono del contador
    function actualizarIcono() {
        notificationBadge.textContent = storedNotifications.length;
        notificationBadge.style.display = storedNotifications.length > 0 ? 'inline' : 'none';
    }

    // Agrega el mensaje y lo guarda
    if (mensaje) {
        storedNotifications.push(mensaje);
        localStorage.setItem('notificaciones', JSON.stringify(storedNotifications));
    }

    window.eliminarNotificacion = function (index) {
        const notificacion = document.getElementById(`notificacion-${index}`);
        iniciarDesintegracion(notificacion, index);
    };

    mostrarNotificacionesGuardadas();
    actualizarIcono();
}

document.addEventListener('DOMContentLoaded', function () {
    mostrarNotificacion();
});

function iniciarDesintegracion(element, index) {
    const texto = element.querySelector('p');
    const letras = texto.innerText.split('').map(letra => {
        const span = document.createElement('span');
        span.textContent = letra;
        span.style.display = 'inline-block';
        element.appendChild(span);
        return span;
    });

    texto.style.opacity = '0';
    const botonEliminar = element.querySelector('.btn-Modal.trash');
    if (botonEliminar) botonEliminar.style.opacity = '0';

    anime.timeline({
        targets: letras,
        easing: 'easeOutExpo',
        duration: 1000,
        delay: anime.stagger(50),
        complete: () => {
            element.remove();
            storedNotifications.splice(index, 1);
            localStorage.setItem('notificaciones', JSON.stringify(storedNotifications));
            mostrarNotificacion();  // Refresca la lista y el contador tras eliminar
        }
    })
        .add({
            translateX: () => anime.random(-100, 100),
            translateY: () => anime.random(-100, 100),
            opacity: 0,
            scale: [1, 0.3]
        });
}

// Agrega el efecto de desenfoque al fondo cuando el modal está abierto
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('notificationModal');

    modal.addEventListener('show.bs.modal', function () {
        document.body.classList.add('blur-background');
    });

    modal.addEventListener('hidden.bs.modal', function () {
        document.body.classList.remove('blur-background');
    });
});
