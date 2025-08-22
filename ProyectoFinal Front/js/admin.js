
    const API_BASE = "https://localhost:7138";
    const token = localStorage.getItem('token');

    if (!token || localStorage.getItem('rol') !== 'Admin') {
      alert('Acceso no autorizado');
      window.location.href = 'index.html';
    }

    document.getElementById('fecha').min = new Date().toISOString().split('T')[0];

    function showMessage(msg, type = 'error') {
      document.getElementById('message').innerHTML = `<div class="message ${type}">${msg}</div>`;
      setTimeout(() => document.getElementById('message').innerHTML = '', 4000);
    }

    function logout() {
      localStorage.clear();
      window.location.href = 'index.html';
    }

    async function apiRequest(url, options = {}) {
      if (token !== 'demo_admin') {
        options.headers = { ...options.headers, 'Authorization': `Bearer ${token}` };
      }
      try {
        const res = await fetch(url, options);
        const text = await res.text(); // evita "Unexpected end of JSON input"
        const data = text ? JSON.parse(text) : {};
        if (!res.ok) throw new Error(data.error || data.message || 'Error en la petición');
        return data;
      } catch (error) {
        throw error;
      }
    }

    async function guardarConfig() {
      try {
        const config = {
          fecha: document.getElementById('fecha').value,
          turno: document.getElementById('turno').value,
          horaInicio: document.getElementById('horaInicio').value + ":00",
          horaFin: document.getElementById('horaFin').value + ":00",
          duracionMinutos: parseInt(document.getElementById('duracion').value),
          estaciones: parseInt(document.getElementById('estaciones').value)
        };

        if (!config.fecha) {
          showMessage('⚠️ Por favor selecciona una fecha');
          return;
        }

        if (token === 'demo_admin') {
          showMessage('✅ Configuración guardada correctamente (demo)', 'success');
          return;
        }

        await apiRequest(`${API_BASE}/api/Config`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(config)
        });

        showMessage('✅ Configuración guardada correctamente', 'success');
      } catch (error) {
        showMessage('❌ Error: ' + error.message);
      }
    }

    async function generarSlots() {
      try {
        const fecha = document.getElementById('fecha').value;
        if (!fecha) {
          showMessage('⚠️ Selecciona una fecha primero');
          return;
        }

        if (token === 'demo_admin') {
          showMessage('✅ Slots generados exitosamente (demo)', 'success');
          verSlots();
          return;
        }

        await apiRequest(`${API_BASE}/api/Config/generar-slots?fecha=${fecha}`, {
          method: 'POST'
        });

        showMessage('✅ Slots generados exitosamente', 'success');
        verSlots();
      } catch (error) {
        showMessage('❌ Error: ' + error.message);
      }
    }

    async function verSlots() {
      try {
        const fecha = document.getElementById('fecha').value;
        if (!fecha) {
          showMessage('⚠️ Selecciona una fecha', 'error');
          return;
        }

        let slots;
        if (token === 'demo_admin') {
          slots = [
            { hora: '08:00:00', capacidad: 5, reservados: 2 },
            { hora: '08:30:00', capacidad: 5, reservados: 5 },
            { hora: '09:00:00', capacidad: 5, reservados: 1 },
            { hora: '09:30:00', capacidad: 5, reservados: 3 }
          ];
        } else {
          slots = await apiRequest(`${API_BASE}/api/Slots?fecha=${fecha}`);
        }

        const container = document.getElementById('slotsContainer');
        if (!slots || slots.length === 0) {
          container.innerHTML = '<p style="text-align: center; color: #666;">No hay slots configurados para esta fecha</p>';
          return;
        }

        container.innerHTML = slots.map(slot => {
          const disponibles = slot.capacidad - slot.reservados;
          const isFull = disponibles === 0;
          const hora = slot.hora.substring(0, 5);
          return `
            <div class="slot ${isFull ? 'full' : 'available'}">
              <div><strong>🕐 ${hora}</strong></div>
              <div>Disponibles: ${disponibles}/${slot.capacidad}</div>
              <div style="margin-top: 8px; font-size: 12px; color: #666;">
                ${isFull ? '🔴 COMPLETO' : '🟢 DISPONIBLE'}
              </div>
            </div>
          `;
        }).join('');
        showMessage(`📊 Mostrando ${slots.length} slots para ${fecha}`, 'success');
      } catch (error) {
        showMessage('❌ Error: ' + error.message);
      }
    }

    // 👇 función para actualizar horas según turno
    function actualizarHoras() {
      const turno = document.getElementById('turno').value;
      const horaInicio = document.getElementById('horaInicio');
      const horaFin = document.getElementById('horaFin');

      if (turno === "Matutino") {
        horaInicio.value = "08:00";
        horaFin.value = "12:00";
      } else if (turno === "Vespertino") {
        horaInicio.value = "14:00";
        horaFin.value = "18:00";
      }
    }

    // inicializar al cargar
    window.addEventListener("DOMContentLoaded", () => actualizarHoras());
  