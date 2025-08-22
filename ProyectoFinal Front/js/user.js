const API_BASE = "https://localhost:7138";
const token = localStorage.getItem('token');
const usuarioId = localStorage.getItem('usuarioId');

// Verificar autenticación
if (!token || localStorage.getItem('rol') !== 'Usuario') {
  alert('Acceso no autorizado');
  window.location.href = 'index.html';
}

// Limitar fecha mínima a hoy
document.getElementById('fechaSeleccionada').min = new Date().toISOString().split('T')[0];

// Cargar al iniciar
window.addEventListener('load', function() {
  cargarFechas();
  cargarMisReservas();
});

// Mostrar mensajes
function showMessage(msg, type = 'error') {
  document.getElementById('message').innerHTML = `<div class="message ${type}">${msg}</div>`;
  setTimeout(() => document.getElementById('message').innerHTML = '', 4000);
}

// Cerrar sesión
function logout() {
  localStorage.clear();
  window.location.href = 'index.html';
}

// Petición API
async function apiRequest(url, options = {}) {
  options.headers = { ...options.headers, 'Authorization': `Bearer ${token}` };
  try {
    const res = await fetch(url, options);
    const text = await res.text();
    let data;
    try { data = text ? JSON.parse(text) : {}; } 
    catch { data = { raw: text }; }
    if (!res.ok) throw new Error(data.error || data.message || text || 'Error en la petición');
    return data;
  } catch (error) {
    throw error;
  }
}

// Cargar fechas disponibles
async function cargarFechas() {
  try {
    const fechas = await apiRequest(`${API_BASE}/api/Config/disponibles`);
    const container = document.getElementById('fechasContainer');
    if (!fechas || fechas.length === 0) {
      container.innerHTML = '<p style="grid-column: 1/-1; text-align: center; color: #666;">No hay fechas disponibles</p>';
      return;
    }

    container.innerHTML = fechas.map(item => {
      const fechaObj = new Date(item.fecha);
      const dia = fechaObj.getDate();
      const nombreMes = fechaObj.toLocaleDateString('es-ES', { month: 'short' }).toUpperCase();
      return `
        <div class="fecha-card" onclick="seleccionarFecha('${item.fecha}')">
          <div style="font-size:24px;font-weight:bold;">${dia}</div>
          <div style="font-size:14px;color:#666;">${nombreMes}</div>
          <div style="margin-top:8px;padding:4px 8px;background:rgba(0,123,255,0.1);border-radius:12px;font-size:12px;">
            ${item.turno}
          </div>
        </div>
      `;
    }).join('');

    showMessage(`📅 ${fechas.length} fechas encontradas`, 'success');

  } catch (error) {
    showMessage('❌ Error al cargar fechas: ' + error.message);
  }
}

// Seleccionar fecha
function seleccionarFecha(fecha) {
  const fechaFormateada = fecha.split('T')[0];
  document.getElementById('fechaSeleccionada').value = fechaFormateada;

  document.querySelectorAll('.fecha-card').forEach(card => card.classList.remove('selected'));
  event.target.closest('.fecha-card').classList.add('selected');

  cargarHorarios();
}

// Cargar horarios de una fecha
async function cargarHorarios() {
  try {
    const fecha = document.getElementById('fechaSeleccionada').value;
    if (!fecha) return showMessage('⚠️ Selecciona una fecha primero');

    const horarios = await apiRequest(`${API_BASE}/api/Slots?fecha=${fecha}`);
    const container = document.getElementById('horariosContainer');
    if (!horarios || horarios.length === 0) {
      container.innerHTML = '<p style="text-align:center;color:#666;">No hay horarios disponibles</p>';
      return;
    }

    container.innerHTML = horarios.map(slot => {
      const disponibles = slot.capacidad - slot.reservados;
      const isFull = disponibles === 0;
      const hora = slot.hora.substring(0,5);
      return `
        <div class="slot-card ${isFull ? 'full' : 'available'}">
          <div style="font-size:18px;font-weight:bold;margin-bottom:8px;">🕐 ${hora}</div>
          <div style="margin-bottom:12px;color:#666;">${disponibles}/${slot.capacidad} disponibles</div>
          ${!isFull ? `<button class="btn-success" onclick="realizarReserva('${fecha}', '${slot.hora}')">✅ Reservar</button>` :
            `<div style="padding:8px;background:#dc3545;color:white;border-radius:4px;font-weight:bold;">❌ COMPLETO</div>`}
        </div>
      `;
    }).join('');

    showMessage(`🕐 ${horarios.length} horarios cargados para ${fecha}`, 'success');
  } catch (error) {
    showMessage('❌ Error al cargar horarios: ' + error.message);
  }
}

// Realizar reserva
async function realizarReserva(fecha, hora) {
  try {
    const confirmar = confirm(`¿Confirmar reserva para ${fecha} a las ${hora.substring(0,5)}?`);
    if (!confirmar) return;

    const resultado = await apiRequest(`${API_BASE}/api/Reservations/${usuarioId}`, {
      method:'POST',
      headers:{'Content-Type':'application/json'},
      body: JSON.stringify({ Fecha: fecha, Hora: hora })
    });

    if (resultado.success || resultado.cita) {
      showMessage('🎉 ¡Reserva creada exitosamente!', 'success');
      cargarHorarios();
      cargarMisReservas();
    } else throw new Error('Error al crear la reserva');

  } catch (error) {
    showMessage('❌ Error al realizar reserva: ' + error.message);
  }
}

// Cargar mis reservas
async function cargarMisReservas() {
  try {
    const data = await apiRequest(`${API_BASE}/api/Reservations/mis-reservas/${usuarioId}`);
    const reservas = data.reservas;

    const container = document.getElementById('reservasContainer');
    if (!reservas || reservas.length === 0) {
      container.innerHTML = '<p style="text-align:center;color:#666;margin:20px 0;">No tienes reservas registradas</p>';
      return;
    }

    const hoy = new Date(); hoy.setHours(0,0,0,0);

    container.innerHTML = reservas.map(reserva => {
      const fecha = new Date(reserva.fecha);
      fecha.setHours(0,0,0,0);
      const fechaFormateada = fecha.toLocaleDateString('es-ES',{ weekday:'long', year:'numeric', month:'long', day:'numeric' });
      const hora = reserva.hora.substring(0,5);
      const citaId = reserva.id ?? reserva.Id;
      const estadoClass = reserva.estado === 'Cancelada' ? 'estado-cancelada' : 'estado-activa';
      const puedeCancelar = reserva.estado !== 'Cancelada' && fecha >= hoy;

      return `
        <div class="reserva-item">
          <div class="reserva-info">
            <div class="reserva-fecha">${fechaFormateada}</div>
            <div class="reserva-hora">🕐 ${hora} hrs</div>
            <div class="reserva-estado ${estadoClass}">${reserva.estado}</div>
          </div>
          ${puedeCancelar ? `<button class="btn-danger" onclick="cancelar('${citaId}')">❌ Cancelar</button>` : ''}
        </div>
      `;
    }).join('');

    showMessage(`📋 ${reservas.length} reservas cargadas`, 'success');
  } catch (error) {
    showMessage('❌ Error al cargar reservas: ' + error.message);
  }
}

// Cancelar reserva
async function cancelar(id) {
  try {
    const confirmar = confirm("¿Seguro que deseas cancelar esta cita?");
    if (!confirmar) return;

    await apiRequest(`${API_BASE}/api/Reservations/cancelar/${id}?usuarioId=${usuarioId}&esAdmin=false`, {
      method: 'PUT'
    });

    showMessage("❌ Cita cancelada", "error");

    cargarMisReservas();
    cargarHorarios();
  } catch (err) {
    showMessage("❌ " + err.message);
  }
}

// Exponer funciones al ámbito global para HTML
window.cargarFechas = cargarFechas;
window.seleccionarFecha = seleccionarFecha;
window.cargarHorarios = cargarHorarios;
window.realizarReserva = realizarReserva;
window.cancelar = cancelar;
window.logout = logout;
