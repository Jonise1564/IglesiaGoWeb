window.correoAccesoActual = "";

document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // 1. EVENT DELEGATION PARA BOTONES DE TABLA
    // ==========================================
    document.addEventListener("click", function (e) {
        const btnEstado = e.target.closest(".btn-cambiar-estado");
        if (btnEstado) {
            confirmarCambioEstado(
                btnEstado.dataset.id,
                btnEstado.dataset.nombre,
                btnEstado.dataset.activar === "true"
            );
            return;
        }

        const btnEditar = e.target.closest(".btn-editar-miembro");
        if (btnEditar) {
            abrirModalEditarMiembro(btnEditar);
            return;
        }
    });

    // ==========================================
    // 2. REFUERZO AL CAMBIAR A PESTAÑA CREDENCIALES
    // ==========================================
    document.addEventListener("shown.bs.tab", function (e) {
        if (e.target && e.target.id === "credenciales-tab") {
            const form = document.getElementById("formPersonasSection");
            const root = form || document;
            const inputCorreo = root.querySelector("#emailAcceso");
            const inputPass = root.querySelector("#password");

            if (inputCorreo) inputCorreo.value = window.correoAccesoActual || "";
            if (inputPass) inputPass.value = "";
        }
    });

    // ==========================================
    // 3. SUBMIT DEL FORMULARIO (CREAR / EDITAR)
    // ==========================================
    const form = document.getElementById("formPersonasSection");

    if (form) {
        form.addEventListener("submit", async function (e) {
            e.preventDefault();

            if (!form.checkValidity()) {
                e.stopPropagation();
                form.classList.add('was-validated');
                return;
            }

            const idElement = form.querySelector("#Id");
            const id = idElement ? parseInt(idElement.value) : 0;

            const formData = new FormData(form);
            const dataObj = {};
            formData.forEach((value, key) => {
                if (key !== "__RequestVerificationToken") {
                    dataObj[key] = value;
                }
            });

            dataObj.FechaNacimiento = (dataObj.FechaNacimiento && dataObj.FechaNacimiento.trim() !== "") ? dataObj.FechaNacimiento : null;
            dataObj.UsuarioId = (dataObj.UsuarioId && dataObj.UsuarioId.toString().trim() !== "") ? parseInt(dataObj.UsuarioId) : null;

            const actionUrl = id > 0 ? `/api/personas/${id}` : "/api/personas";
            const httpMethod = id > 0 ? "PUT" : "POST";

            try {
                Swal.fire({
                    title: 'Procesando...',
                    text: 'Guardando los cambios en el sistema.',
                    allowOutsideClick: false,
                    didOpen: () => Swal.showLoading()
                });

                const response = await fetch(actionUrl, {
                    method: httpMethod,
                    body: JSON.stringify(dataObj),
                    headers: { "Content-Type": "application/json" }
                });

                if (response.ok) {
                    let mensajeExito = id > 0 ? 'Miembro actualizado con éxito.' : 'Miembro creado con éxito.';

                    if (httpMethod === "POST") {
                        const resultado = await response.json();
                        mensajeExito = `Miembro ${resultado.nombres} guardado correctamente.`;
                    }

                    Swal.fire({
                        title: '¡Completado!',
                        text: mensajeExito,
                        icon: 'success',
                        confirmButtonText: 'Aceptar',
                        confirmButtonColor: '#0d6efd'
                    }).then(() => window.location.reload());
                } else {
                    const errorJson = await response.json();
                    Swal.fire({
                        title: 'No se pudo guardar',
                        text: errorJson.mensaje || 'Verifique los datos ingresados en el formulario.',
                        icon: 'error',
                        confirmButtonText: 'Corregir',
                        confirmButtonColor: '#dc3545'
                    });
                }
            } catch (error) {
                console.error("Error crítico en AJAX hacia el API:", error);
                Swal.fire({
                    title: 'Error de Red',
                    text: 'No se pudo conectar con el servidor API. Reintente en unos instantes.',
                    icon: 'warning',
                    confirmButtonText: 'Entendido',
                    confirmButtonColor: '#ffc107'
                });
            }
        });
    }
});

// ==========================================
// 4. FUNCIONES GLOBALES DE SOPORTE
// ==========================================

window.confirmarCambioEstado = async function (id, nombre, activar) {
    const accionTexto = activar ? 'activar' : 'desactivar';
    const accionPasado = activar ? 'activado' : 'desactivado';
    const colorBoton = activar ? '#198754' : '#ffc107';

    const resultado = await Swal.fire({
        title: `¿Querés ${accionTexto} a ${nombre}?`,
        text: `El miembro cambiará su estado a ${accionPasado}.`,
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: colorBoton,
        cancelButtonColor: '#6c757d',
        confirmButtonText: `Sí, ${accionTexto}`,
        cancelButtonText: 'Cancelar'
    });

    if (!resultado.isConfirmed) return;

    try {
        const response = await fetch(`/api/personas/${id}/estado?activar=${activar}`, {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' }
        });

        const data = await response.json();

        if (response.ok) {
            await Swal.fire({
                title: '¡Completado!',
                text: data.mensaje || `El miembro fue ${accionPasado} correctamente.`,
                icon: 'success',
                timer: 1500,
                showConfirmButton: false
            });
            window.location.reload();
        } else {
            Swal.fire({
                title: 'No se pudo cambiar el estado',
                text: data.mensaje || 'Ocurrió un error en el servidor.',
                icon: 'error'
            });
        }
    } catch (error) {
        console.error('Error en la petición AJAX:', error);
        Swal.fire({
            title: 'Error de Red',
            text: 'No se pudo comunicar con el servidor.',
            icon: 'warning'
        });
    }
};

window.abrirModalNuevoMiembro = function () {
    window.correoAccesoActual = "";
    const form = document.getElementById("formPersonasSection");
    if (form) {
        form.reset();
        form.classList.remove('was-validated');
        const idElem = form.querySelector("#Id");
        if (idElem) idElem.value = "0";
        const usuarioIdElem = form.querySelector("#UsuarioId");
        if (usuarioIdElem) usuarioIdElem.value = "";

        const emailAccesoInput = form.querySelector("#emailAcceso");
        if (emailAccesoInput) emailAccesoInput.value = "";
        const passwordInput = form.querySelector("#password");
        if (passwordInput) passwordInput.value = "";

        const primeraTab = form.querySelector("#datos-tab");
        if (primeraTab) bootstrap.Tab.getOrCreateInstance(primeraTab).show();

        const modalElement = document.getElementById("miembroModal") || form.closest(".modal");
        if (modalElement) {
            const titleElem = modalElement.querySelector("#miembroModalLabel");
            if (titleElem) titleElem.textContent = "Nuevo Miembro";
            bootstrap.Modal.getOrCreateInstance(modalElement).show();
        }
    }
};

window.abrirModalEditarMiembro = async function (btn) {
    const id = btn.dataset.id;
    if (!id) return;

    window.correoAccesoActual = "";
    const form = document.getElementById("formPersonasSection");
    const root = form || document;

    const emailAccesoInput = root.querySelector("#emailAcceso");
    const passwordInput = root.querySelector("#password");
    const usuarioIdElem = root.querySelector("#UsuarioId");

    if (emailAccesoInput) emailAccesoInput.value = "";
    if (passwordInput) passwordInput.value = "";
    if (usuarioIdElem) usuarioIdElem.value = "";

    try {
        const response = await fetch(`/api/personas/${id}`);
        if (!response.ok) throw new Error("No se pudo obtener la información de la persona.");

        const personaData = await response.json();

        window.correoAccesoActual = (personaData.emailAcceso ?? personaData.EmailAcceso ?? "").trim();

        cargarMiembroEnFormulario(personaData);

        if (emailAccesoInput) {
            emailAccesoInput.value = window.correoAccesoActual;
        }

        const primeraTab = root.querySelector("#datos-tab");
        if (primeraTab) bootstrap.Tab.getOrCreateInstance(primeraTab).show();

        const modalElement = document.getElementById("miembroModal") || (form ? form.closest(".modal") : document.querySelector(".modal"));
        if (modalElement) {
            const titleElem = modalElement.querySelector("#miembroModalLabel");
            if (titleElem) titleElem.textContent = "Modificar Miembro";
            bootstrap.Modal.getOrCreateInstance(modalElement).show();
        }

        setTimeout(() => {
            if (emailAccesoInput) emailAccesoInput.value = window.correoAccesoActual;
            if (passwordInput) passwordInput.value = "";
        }, 150);

    } catch (error) {
        console.error("Error al cargar los datos para editar:", error);
        Swal.fire({
            title: 'Error',
            text: 'No se pudieron cargar los datos del miembro seleccionado.',
            icon: 'error'
        });
    }
};

window.cargarMiembroEnFormulario = function (p) {
    if (!p) return;
    const form = document.getElementById("formPersonasSection");
    const root = form || document;

    const setVal = (id, val) => {
        const el = root.querySelector(`#${id}`);
        if (el) el.value = val !== null && val !== undefined ? val : "";
    };

    setVal("Id", p.Id ?? p.id ?? 0);
    setVal("Activo", p.Activo !== undefined ? p.Activo : (p.activo !== undefined ? p.activo : true));
    setVal("DocumentoIdentidad", p.DocumentoIdentidad ?? p.documentoIdentidad);
    setVal("Nombres", p.Nombres ?? p.nombres);
    setVal("Apellidos", p.Apellidos ?? p.apellidos);
    setVal("Genero", p.Genero ?? p.genero);
    setVal("EstadoCivil", p.EstadoCivil ?? p.estadoCivil);

    const fechaInput = root.querySelector("#FechaNacimiento");
    const fechaVal = p.FechaNacimiento ?? p.fechaNacimiento;
    if (fechaInput) {
        if (fechaVal) {
            const fecha = new Date(fechaVal);
            if (!isNaN(fecha.getTime())) {
                const yyyy = fecha.getFullYear();
                const mm = String(fecha.getMonth() + 1).padStart(2, '0');
                const dd = String(fecha.getDate()).padStart(2, '0');
                fechaInput.value = `${yyyy}-${mm}-${dd}`;
            } else {
                fechaInput.value = fechaVal;
            }
        } else {
            fechaInput.value = "";
        }
    }

    setVal("Email", p.Email ?? p.email);
    setVal("Telefono", p.Telefono ?? p.telefono);
    setVal("TelefonoAlternativo", p.TelefonoAlternativo ?? p.telefonoAlternativo);
    setVal("Direccion", p.Direccion ?? p.direccion);
    setVal("Ciudad", p.Ciudad ?? p.ciudad);
    setVal("EstadoProvincia", p.EstadoProvincia ?? p.estadoProvincia);
    setVal("CodigoPostal", p.CodigoPostal ?? p.codigoPostal);
    setVal("Pais", (p.Pais ?? p.pais) || "Argentina");
    setVal("TipoPersona", (p.TipoPersona ?? p.tipoPersona) || "Miembro");
    setVal("UsuarioId", p.UsuarioId ?? p.usuarioId ?? "");
    setVal("emailAcceso", p.emailAcceso ?? p.EmailAcceso ?? "");
};