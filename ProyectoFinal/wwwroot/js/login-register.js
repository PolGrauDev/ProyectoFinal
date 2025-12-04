(function () {
    // =========================
    // Validaciones
    // =========================
    function isValidEmail(email) {
        return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email || "");
    }

    function isValidPassword(pw) {
        // 9-32 caracteres, al menos una mayúscula, una minúscula y un símbolo
        return /^(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z0-9]).{9,32}$/.test(pw || "");
    }

    function setError(id, message) {
        const el = document.getElementById(id);
        if (!el) return;
        el.textContent = message || "";
        el.classList.toggle("visible", !!message);
        el.style.display = message ? "block" : "none";
    }

    // =========================
    // LOGIN
    // =========================
    const btnLogin = document.getElementById('btn-login');
    if (btnLogin) {
        btnLogin.addEventListener('click', async (e) => {
            e.preventDefault();
            setError('login-error', '');

            const email = document.getElementById('email_login').value.trim();
            const password = document.getElementById('password_login').value;

            if (!email || !password) return setError('login-error', 'Faltan datos de login');
            if (!isValidEmail(email)) return setError('login-error', 'Formato de correo inválido');

            try {
                const res = await fetch('/Account/Login', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ correo: email, password })
                });
                if (res.ok) {
                    window.location.href = '/Home/Main';
                } else {
                    const text = await res.text();
                    setError('login-error', text || 'Combinación email/contraseña inválida');
                }
            } catch {
                setError('login-error', 'Error de conexión con el servidor');
            }
        });
    }

    // =========================
    // REGISTRO
    // =========================
    const btnRegister = document.getElementById('btn-register');
    if (btnRegister) {
        btnRegister.addEventListener('click', async (e) => {
            e.preventDefault();
            setError('register-error', '');

            const userName = document.getElementById('username_reg').value.trim();
            const email = document.getElementById('email_reg').value.trim();
            const password = document.getElementById('password_reg').value;
            const confirm = document.getElementById('password_confirmation').value;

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

            try {
                const res = await fetch('/Account/Register', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ userName, correo: email, password })
                });
                if (res.ok) {
                    window.location.href = '/Home/Main';
                } else {
                    const text = await res.text();
                    setError('register-error', text || 'Error en el registro');
                }
            } catch {
                setError('register-error', 'Error de conexión con el servidor');
            }
        });
    }
})();