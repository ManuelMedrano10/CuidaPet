function renderPetCards(container, mascotas) {
    container.replaceChildren();

    if (!Array.isArray(mascotas) || mascotas.length === 0) {
        const empty = document.createElement('p');
        empty.className = 'tutor-panel-empty-text';
        empty.textContent = 'Este tutor aún no tiene mascotas registradas.';
        container.appendChild(empty);
        return;
    }

    mascotas.forEach((m) => {
        const card = document.createElement('a');
        card.className = 'pet-preview-card pet-preview-link';
        card.href = m.editUrl || '#';
        card.title = `Editar ${m.nombre}`;

        if (m.especieId === 1 || m.especieId === 2) {
            const img = document.createElement('img');
            img.src = m.especieId === 1 ? '/img/icon-pet-dog.svg' : '/img/icon-pet-cat.svg';
            img.alt = m.nombre || '';
            img.className = 'pet-preview-avatar';
            card.appendChild(img);
        } else {
            const fallback = document.createElement('div');
            fallback.className = 'pet-fallback-avatar';
            fallback.setAttribute('aria-hidden', 'true');
            const icon = document.createElement('span');
            icon.className = 'material-symbols-outlined';
            icon.textContent = 'pets';
            fallback.appendChild(icon);
            card.appendChild(fallback);
        }

        const info = document.createElement('div');
        info.className = 'pet-preview-info';

        const name = document.createElement('span');
        name.className = 'pet-preview-name';
        name.textContent = `${m.nombre} · ${m.especie}`;

        const meta = document.createElement('span');
        meta.className = 'pet-preview-meta';
        meta.textContent = m.detalles || 'Sin detalles adicionales';

        info.append(name, meta);

        const badge = document.createElement('span');
        const hasRecetas = (m.recetas || 0) > 0;
        badge.className = `cp-pill ${hasRecetas ? 'cp-pill-vet' : 'cp-pill-neutral'} pet-preview-badge`;
        badge.textContent = !hasRecetas ? 'Sin receta' : (m.recetas === 1 ? '1 receta' : `${m.recetas} recetas`);

        card.append(info, badge);
        container.appendChild(card);
    });
}

document.addEventListener('click', (e) => {
    const toggleBtn = e.target.closest('[data-toggle-password]');
    if (toggleBtn) {
        const input = document.querySelector(toggleBtn.getAttribute('data-toggle-password'));
        if (!input) return;

        const isPassword = input.type === 'password';
        input.type = isPassword ? 'text' : 'password';

        const icon = toggleBtn.querySelector('.material-symbols-outlined');
        if (icon) icon.textContent = isPassword ? 'visibility_off' : 'visibility';
        return;
    }

    const forgotLink = e.target.closest('[data-forgot-password]');
    if (forgotLink) {
        e.preventDefault();
        alert('Solicita el restablecimiento de tu clave al administrador de tu clínica.');
        return;
    }

    const tutorRow = e.target.closest('[data-tutor-row]');
    if (tutorRow && !e.target.closest('a, button')) {
        document.querySelectorAll('[data-tutor-row].is-selected').forEach((row) => {
            row.classList.remove('is-selected');
        });
        tutorRow.classList.add('is-selected');

        const setText = (selector, value) => {
            const el = document.querySelector(selector);
            if (el) el.textContent = value;
        };

        setText('[data-panel-name]', tutorRow.dataset.tutorName || '');
        setText('[data-panel-phone]', tutorRow.dataset.tutorPhone || '');
        setText('[data-panel-email]', tutorRow.dataset.tutorEmail || '');
        setText('[data-panel-pets-count]', tutorRow.dataset.tutorPets || '0');

        const waLink = document.querySelector('[data-panel-whatsapp]');
        if (waLink) waLink.href = `https://wa.me/${tutorRow.dataset.tutorDigits || ''}`;

        const detailsLink = document.querySelector('[data-panel-details]');
        if (detailsLink) detailsLink.href = tutorRow.dataset.tutorDetailsUrl || '#';

        const editLink = document.querySelector('[data-panel-edit]');
        if (editLink) editLink.href = tutorRow.dataset.tutorEditUrl || '#';

        const addPetLink = document.querySelector('[data-panel-add-pet]');
        if (addPetLink) addPetLink.href = tutorRow.dataset.tutorAddPetUrl || '#';

        const hiddenTutorId = document.querySelector('[data-panel-tutor-id]');
        if (hiddenTutorId) hiddenTutorId.value = tutorRow.dataset.tutorId || '';

        const petsContainer = document.querySelector('[data-panel-pets-list]');
        if (petsContainer) {
            try {
                const mascotas = JSON.parse(tutorRow.dataset.tutorMascotas || '[]');
                renderPetCards(petsContainer, mascotas);
            } catch {
                renderPetCards(petsContainer, []);
            }
        }
    }
});
