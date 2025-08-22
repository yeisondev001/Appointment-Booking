const API_BASE = "https://localhost:7138";
const token = localStorage.getItem('token');
const rol = localStorage.getItem('rol');
const usuarioIdActual = parseInt(localStorage.getItem('usuarioId'));

if (!token || rol !== 'Admin') {
  alert('Acceso no autorizado');
  window.location.href = 'index.html';
}

function logout() {
  localStorage.clear();
  window.location.href = 'index.html';
}

function showMessage(msg, type = 'error') {
  document.getElementById('message').innerHTML = `<div class="message ${type}">${msg}</div>`;
  setTimeout(() => document.getElementById('message').innerHTML = '', 4000);
}

async function apiRequest(url, options = {}) {
  if (token !== 'demo_admin') {
    options.headers = { ...options.headers, 'Authorization': `Bearer ${token}` };
  }
  try {
    const res = await fetch(url, options);
    const text = await res.text();
    const data = text ? JSON.parse(text) : {};
    if (!res.ok) throw new Error(data.error || data.message || 'Error en la petición');
    return data;
  } catch (error) {
    throw error;
  }
}

function formatHora(h) {
  if (typeof h === 'string') {
    if (/^\d{2}:\d{2}(:\d{2})?$/.test(h)) return h.substring(0,5);
    if (h.startsWith('PT')) {
      const hh = parseInt((h.match(/(\d+)H/) || [])[1] || '0', 10);
      const mm = parseInt((h.match(/(\d+)M/) || [])[1] || '0', 10);
      return `${String(hh).padStart(2,'0')}:${String(mm).padStart(2,'0')}`;
    }
  }
  if (h && typeof h === 'object') {
    const hh = h.hours ?? h.Hours ?? 0;
    const mm = h.minutes ?? h.Minutes ?? 0;
    return `${String(hh).padStart(2,'0')}:${String(mm).padStart(2,'0')}`;
  }
  return '—';
}

function formatFecha(f) {
  if (typeof f === 'string') {
    const datePart = f.split('T')[0];
    if (/^\d{4}-\d{2}-\d{2}$/.test(datePart)) {
      const [y, m, d] = datePart.split('-').map(Number);
      const fixed = new Date(Date.UTC(y, m - 1, d, 12, 0, 0));
      return fixed.toLocaleDateString('es-ES');
    }
    const parsed = new Date(f);
    if (!isNaN(parsed)) return parsed.toLocaleDateString('es-ES');
  } else if (f) {
    const parsed = new Date(f);
    if (!isNaN(parsed)) return parsed.toLocaleDateString('es-ES');
  }
  return '—';
}

function pick(val, ...paths) {
  for (const p of paths) {
    const parts = p.split('.');
    let cur = val;
    let ok = true;
    for (const part of parts) {
      if (cur && Object.prototype.hasOwnProperty.call(cur, part)) {
        cur = cur[part];
      } else {
        ok = false; break;
      }
    }
    if (ok && cur != null) return cur;
  }
  return undefined;
}

async function cargarReservas() {
  try {
    const fecha = document.getElementById('fechaFiltro').value;
    const usuarioFiltro = document.getElementById('usuarioFiltro').value;

    let reservas = [];

    if (fecha && usuarioFiltro) {
      let data = await apiRequest(`${API_BASE}/api/Reservations/por-fecha/${fecha}`);
      reservas = data.filter(r => {
        const idUsuario = r.usuarioId ?? pick(r, 'usuario.id', 'usuario.Id');
        return idUsuario == usuarioFiltro;
      });
    } 
    else if (fecha) {
      reservas = await apiRequest(`${API_BASE}/api/Reservations/por-fecha/${fecha}`);
    } 
    else if (usuarioFiltro) {
      const data = await apiRequest(`${API_BASE}/api/Reservations/mis-reservas/${usuarioFiltro}`);
      reservas = data.reservas;
    } 
    else {
      reservas = await apiRequest(`${API_BASE}/api/Reservations/todas`);
    }

    const tbody = document.getElementById("tablaReservas");
    if (!reservas || reservas.length === 0) {
      tbody.innerHTML = `<tr><td colspan="8" style="color:#666;">No se encontraron reservas</td></tr>`;
      return;
    }

    tbody.innerHTML = reservas.map(r => {
      const citaId = r.id ?? r.Id ?? null;
      if (!citaId) return "";

      const idUsuario = r.usuarioId ?? pick(r, 'usuario.id', 'usuario.Id') ?? '—';
      const nombre = r.nombreUsuario ?? pick(r, 'usuario.nombre', 'usuario.Nombre') ?? '—';
      const email  = r.emailUsuario  ?? pick(r, 'usuario.email',  'usuario.Email')  ?? '—';

      const fechaFmt = formatFecha(r.fecha);
      const horaFmt  = formatHora(r.hora);

      let estadoClass = "estado-pendiente";
      if (r.estado === "Confirmada") estadoClass = "estado-confirmada";
      else if (r.estado === "Cancelada") estadoClass = "estado-cancelada";
      else if (r.estado === "Completada") estadoClass = "estado-completada";

      // Solo admin o dueño de la reserva puede cancelar
      const puedeCancelar = rol === 'Admin' || idUsuario === usuarioIdActual;

      return `
        <tr>
          <td>${citaId}</td>
          <td>${idUsuario}</td>
          <td>${nombre}</td>
          <td>${email}</td>
          <td>${fechaFmt}</td>
          <td>${horaFmt}</td>
          <td><span class="estado ${estadoClass}">${r.estado}</span></td>
          <td>
            ${
              r.estado === "Pendiente"
                ? `<button class="btn-confirm" onclick="confirmar(${citaId})">Confirmar</button>
                   ${puedeCancelar ? `<button class="btn-danger" onclick="cancelar(${citaId})">Cancelar</button>` : ''}`
                : r.estado === "Confirmada"
                  ? `${puedeCancelar ? `<button class="btn-danger" onclick="cancelar(${citaId})">Cancelar</button>` : ''}`
                  : `—`
            }
          </td>
        </tr>
      `;
    }).join("");

    showMessage(`📋 ${reservas.length} reservas cargadas`, "success");
  } catch (error) {
    showMessage("❌ Error al cargar reservas: " + error.message);
  }
}

async function confirmar(id) {
  try {
    await apiRequest(`${API_BASE}/api/Reservations/confirmar/${id}`, { method: "PUT" });
    showMessage("✅ Cita confirmada", "success");
    cargarReservas();
  } catch (err) {
    showMessage("❌ " + err.message);
  }
}

async function cancelar(id) {
  try {
    const confirmarAccion = confirm("¿Seguro que deseas cancelar esta cita?");
    if (!confirmarAccion) return;

    await apiRequest(`${API_BASE}/api/Reservations/cancelar/${id}?usuarioId=${usuarioIdActual}&esAdmin=${rol === 'Admin'}`, {
      method: 'PUT'
    });

    showMessage("❌ Cita cancelada", "error");
    cargarReservas();
  } catch (err) {
    showMessage("❌ No puedes cancelar: " + err.message);
  }
}

window.addEventListener("load", cargarReservas);
