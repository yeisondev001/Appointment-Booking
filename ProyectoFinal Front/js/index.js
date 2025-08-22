const API_BASE = "https://localhost:7138";
let isRegisterMode = false;

function showMessage(msg, type = 'error') {
    document.getElementById('message').innerHTML = `<div class="message ${type}">${msg}</div>`;
    setTimeout(() => document.getElementById('message').innerHTML = '', 4000);
}

function toggleRegister() {
    isRegisterMode = !isRegisterMode;
    document.getElementById('nombre').className = isRegisterMode ? '' : 'hidden';
    document.getElementById('adminCheck').className = isRegisterMode ? 'checkbox-container' : 'checkbox-container hidden';
    event.target.textContent = isRegisterMode ? 'Cancelar' : 'Registrarse';
}

async function auth() {
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;
    
    // Verificación básica de los campos de correo y contraseña
    if (!email || !password) {
        showMessage('Por favor completa todos los campos');
        return;
    }

    // Crear el objeto `body` antes de agregar propiedades adicionales
    let body = { email, password };

    // Si estamos en modo registro, agregar el nombre y rol
    if (isRegisterMode) {
        const nombre = document.getElementById('nombreInput').value;
        if (!nombre) {
            showMessage('El nombre es requerido para el registro');
            return;
        }
        body.nombre = nombre;
        body.rol = document.getElementById('isAdmin').checked ? 'Admin' : 'Usuario';
    }

    try {
        const endpoint = isRegisterMode ? '/api/Auth/register' : '/api/Auth/login';

        const res = await fetch(`${API_BASE}${endpoint}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
        });

        const data = await res.json();
        
        if (!res.ok) {
            throw new Error(data.message || 'Error en la autenticación');
        }

        // Guardar datos en localStorage
        localStorage.setItem('usuarioId', data.id);
        localStorage.setItem('nombre', data.nombre);
        localStorage.setItem('token', data.token);
        localStorage.setItem('rol', data.rol);
        
        showMessage('✅ Éxito! Redirigiendo...', 'success');
        setTimeout(() => {
            window.location.href = data.rol === 'Admin' ? 'admin.html' : 'user.html';
        }, 1500);

    } catch (error) {
        showMessage('❌ ' + error.message);
    }
}

function demoLogin(rol) {
    localStorage.setItem('token', `demo_${rol.toLowerCase()}`);
    localStorage.setItem('rol', rol);
    showMessage(`✅ Accediendo como ${rol}...`, 'success');
    setTimeout(() => {
        window.location.href = rol === 'Admin' ? 'admin.html' : 'user.html';
    }, 1000);
}

document.getElementById('authForm').addEventListener('submit', function(e) {
    e.preventDefault();
    auth();
});
