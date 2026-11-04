(() => {
    const modal = document.querySelector("#task-modal");
    const openButtons = document.querySelectorAll("[data-open-task-modal]");
    const closeButtons = document.querySelectorAll("[data-close-task-modal]");
    const form = modal?.querySelector("form");

    if (modal) {
        const open = () => {
            modal.hidden = false;
            document.body.classList.add("modal-open");
            modal.querySelector('input[name$=".Title"]')?.focus();
        };
        const close = () => {
            modal.hidden = true;
            document.body.classList.remove("modal-open");
            openButtons[0]?.focus();
        };

        openButtons.forEach(button => button.addEventListener("click", open));
        closeButtons.forEach(button => button.addEventListener("click", close));
        modal.addEventListener("click", event => {
            if (event.target === modal) close();
        });
        document.addEventListener("keydown", event => {
            if (event.key === "Escape" && !modal.hidden) close();
        });
        if (modal.dataset.reopen === "true") open();
        form?.addEventListener("submit", event => {
            if (!form.reportValidity()) event.preventDefault();
        });
    }

    document.querySelectorAll("[data-confirm-delete]").forEach(deleteForm => {
        deleteForm.addEventListener("submit", event => {
            if (!window.confirm("Видалити це завдання? Цю дію не можна скасувати.")) {
                event.preventDefault();
            }
        });
    });

    const authenticated = document.body.dataset.authenticated === "true";
    const profileForm = document.querySelector("#profile-form");
    const nameInput = document.querySelector("#profile-name");
    const themeToggle = document.querySelector("#theme-toggle");
    const applyTheme = isDark => {
        document.body.classList.toggle("dark-theme", isDark);
        if (themeToggle) themeToggle.checked = isDark;
    };

    try {
        const storedName = localStorage.getItem("studyplanner.name") || "";
        const storedTheme = localStorage.getItem("studyplanner.theme") === "dark";
        const displayedName = authenticated ? "" : storedName;
        if (nameInput) nameInput.value = storedName;
        if (!authenticated) {
            document.querySelectorAll("[data-profile-name]").forEach(element => {
                element.textContent = displayedName || "Студент";
            });
            document.querySelectorAll("[data-greeting-name]").forEach(element => {
                element.textContent = displayedName || "студенте";
            });
            document.querySelectorAll("[data-profile-initials]").forEach(element => {
                element.textContent = displayedName ? displayedName.trim().charAt(0).toLocaleUpperCase("uk-UA") : "S";
            });
        }
        applyTheme(storedTheme);

        profileForm?.addEventListener("submit", event => {
            event.preventDefault();
            const name = nameInput.value.trim();
            if (name.length > 40) return;
            localStorage.setItem("studyplanner.name", name);
            if (!authenticated) {
                document.querySelectorAll("[data-profile-name]").forEach(element => {
                    element.textContent = name || "Студент";
                });
                document.querySelectorAll("[data-greeting-name]").forEach(element => {
                    element.textContent = name || "студенте";
                });
                document.querySelectorAll("[data-profile-initials]").forEach(element => {
                    element.textContent = name ? name.charAt(0).toLocaleUpperCase("uk-UA") : "S";
                });
            }
            const message = document.querySelector("#profile-message");
            if (message) {
                message.textContent = "Ім’я збережено.";
                message.hidden = false;
            }
        });

        themeToggle?.addEventListener("change", () => {
            localStorage.setItem("studyplanner.theme", themeToggle.checked ? "dark" : "light");
            applyTheme(themeToggle.checked);
        });
    } catch (error) {
        console.error("Не вдалося зберегти налаштування браузера.", error);
    }
})();
