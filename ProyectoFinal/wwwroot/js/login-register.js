// wwwroot/js/login-register.js
(function () {
    console.log("login-register.js cargado");

    function isValidEmail(email) {
        return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email || "");
    }

    function isValidPassword(pw) {
        return /^(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z0-9]).{9,32}$/.test(pw || "");
    }

    function setError(id, message, type = 'error') {
        const el = document.getElementById(id);
        if (!el) return;

        el.textContent = message || "";
        el.classList.toggle("visible", !!message);
        el.style.display = message ? "block" : "none";

        if (type === 'success') {
            el.style.backgroundColor = "green";
            el.style.color = "white";
        } else {
            el.style.backgroundColor = "red";
            el.style.color = "white";
        }
    }

    // Lee el token antiforgery renderizado por @Html.AntiForgeryToken()
    function getRequestVerificationToken() {
        const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        return tokenInput ? tokenInput.value : null;
    }

    document.addEventListener("DOMContentLoaded", function () {
        console.log("DOM listo - inicializando login/register");

        const loginView = document.getElementById('login-view');
        const registerView = document.getElementById('register-view');
        const showRegister = document.getElementById('show-register');
        const showLogin = document.getElementById('show-login');
        const btnLogin = document.getElementById('btn-login');
        const btnRegister = document.getElementById('btn-register');

        if (!loginView || !registerView) {
            console.warn("login-register: contenedores login/register no encontrados");
            return;
        }

        if (showRegister) {
            showRegister.addEventListener('click', function (e) {
                e.preventDefault();
                loginView.classList.add('d-none');
                registerView.classList.remove('d-none');
                setError('login-error', '');
            });
        }

        if (showLogin) {
            showLogin.addEventListener('click', function (e) {
                e.preventDefault();
                registerView.classList.add('d-none');
                loginView.classList.remove('d-none');
                setError('register-error', '');
            });
        }

        // LOGIN
        if (btnLogin) {
            btnLogin.addEventListener('click', async function (e) {
                e.preventDefault();
                setError('login-error', '');

                const emailEl = document.getElementById('email_login');
                const passwordEl = document.getElementById('password_login');
                const email = emailEl ? emailEl.value.trim() : "";
                const password = passwordEl ? passwordEl.value : "";

                if (!email || !password) return setError('login-error', 'Faltan datos de login');
                if (!isValidEmail(email)) return setError('login-error', 'Formato de correo inválido');

                const token = getRequestVerificationToken();

                try {
                    const res = await fetch('/Account/Login', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            'RequestVerificationToken': token || ''
                        },
                        body: JSON.stringify({ Correo: email, Password: password })
                    });
                    if (res.ok) {
                        const data = await res.json().catch(() => null);
                        if (data && data.profileComplete === false) {
                            window.location.href = '/Usuario/ModificarPerfil?id=' + encodeURIComponent(data.id);
                        } else {
                            window.location.href = '/Home/Main';
                        }
                    } else {
                        const text = await res.text();
                        setError('login-error', text || 'Combinación email/contraseña inválida');
                    }
                } catch (err) {
                    console.error(err);
                    setError('login-error', 'Error de conexión con el servidor');
                }
            });
        }

        // REGISTRO
        if (btnRegister) {
            btnRegister.addEventListener('click', async function (e) {
                e.preventDefault();
                setError('register-error', '');

                const userNameEl = document.getElementById('username_reg');
                const emailEl = document.getElementById('email_reg');
                const passwordEl = document.getElementById('password_reg');
                const confirmEl = document.getElementById('password_confirmation');

                const userName = userNameEl ? userNameEl.value.trim() : "";
                const email = emailEl ? emailEl.value.trim() : "";
                const password = passwordEl ? passwordEl.value : "";
                const confirm = confirmEl ? confirmEl.value : "";

                if (!userName || !email || !password || !confirm)
                    return setError('register-error', 'Faltan datos obligatorios');

                if (userName.includes(' '))
                    return setError('register-error', 'El usuario no puede contener espacios');

                if (!isValidEmail(email))
                    return setError('register-error', 'Formato de correo inválido');

                if (password !== confirm)
                    return setError('register-error', 'Las contraseñas no coinciden');

                if (!isValidPassword(password))
                    return setError('register-error', 'La contraseña debe tener 9-32 caracteres, con mayúscula, minúscula y símbolo');

                const token = getRequestVerificationToken();

                try {
                    const res = await fetch('/Account/Register', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            'RequestVerificationToken': token || ''
                        },
                        body: JSON.stringify({ UserName: userName, Correo: email, Password: password })
                    });
                    if (res.ok) {
                        const data = await res.json().catch(() => null);
                        if (data && data.profileComplete === false) {
                            setError('register-error', 'Usuario registrado con éxito', 'success');
                            setTimeout(() => {
                                window.location.href = '/Usuario/ModificarPerfil?id=' + encodeURIComponent(data.id);
                            }, 2000);
                        } else {
                            setError('register-error', 'Usuario registrado con éxito', 'success');
                            setTimeout(() => {
                                window.location.href = '/Home/Main';
                            }, 2000);
                        }
                    } else {
                        const text = await res.text();
                        if (text.includes("UserName ya está registrado")) {
                            console.warn("Error ocultado: UserName ya está registrado");
                            setError('register-error', 'Error en el registro. Intenta nuevamente.');
                        } else {
                            setError('register-error', text || 'Error en el registro');
                        }
                    }
                } catch (err) {
                    console.error(err);
                    setError('register-error', 'Error de conexión con el servidor');
                }
            });
        }
    });
})();