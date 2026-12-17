// AJAX-корзина, автодополнение поиска, динамический пересчёт способов доставки

document.addEventListener('DOMContentLoaded', function () {
    initCartAjax();
    initSearchAutocomplete();
    initDeliveryMethodsAjax();
    updateCartBadge();
});

// ---------- AJAX-корзина ----------
function initCartAjax() {
    document.querySelectorAll('[data-cart-add]').forEach(btn => {
        btn.addEventListener('click', async function (e) {
            e.preventDefault();
            const productId = this.getAttribute('data-cart-add');
            const response = await fetch(`/Cart/AddAjax?id=${productId}`, { method: 'POST' });
            if (response.ok) {
                updateCartBadge();
                showToast('Товар добавлен в корзину');
            }
        });
    });

    document.querySelectorAll('[data-cart-remove]').forEach(btn => {
        btn.addEventListener('click', async function (e) {
            e.preventDefault();
            const productId = this.getAttribute('data-cart-remove');
            const response = await fetch(`/Cart/RemoveAjax?productId=${productId}`, { method: 'POST' });
            if (response.ok) {
                this.closest('tr')?.remove();
                updateCartBadge();
            }
        });
    });

    document.querySelectorAll('[data-cart-update]').forEach(form => {
        form.addEventListener('submit', async function (e) {
            e.preventDefault();
            const productId = this.querySelector('[name="productId"]').value;
            const quantity = this.querySelector('[name="quantity"]').value;
            const response = await fetch(`/Cart/UpdateAjax?productId=${productId}&quantity=${quantity}`, { method: 'POST' });
            if (response.ok) {
                updateCartBadge();
            }
        });
    });
}

async function updateCartBadge() {
    try {
        const response = await fetch('/Cart/Count');
        if (response.ok) {
            const count = await response.text();
            const badge = document.getElementById('cart-badge');
            if (badge) badge.textContent = count;
        }
    } catch (e) {
        console.error('Ошибка обновления бейджа корзины:', e);
    }
}

// ---------- Автодополнение поиска ----------
function initSearchAutocomplete() {
    const input = document.getElementById('search-input');
    const list = document.getElementById('search-suggestions');
    if (!input || !list) return;

    let timeout = null;
    input.addEventListener('input', function () {
        clearTimeout(timeout);
        const query = this.value.trim();
        if (query.length < 2) {
            list.innerHTML = '';
            list.style.display = 'none';
            return;
        }
        timeout = setTimeout(async () => {
            const response = await fetch(`/api/products?search=${encodeURIComponent(query)}`);
            if (!response.ok) return;
            const products = await response.json();
            list.innerHTML = '';
            if (products.length === 0) {
                list.style.display = 'none';
                return;
            }
            products.slice(0, 5).forEach(p => {
                const item = document.createElement('a');
                item.className = 'list-group-item list-group-item-action';
                item.href = `/Shop/Product/${p.id}`;
                item.textContent = `${p.name} — ${p.price.toLocaleString('ru-RU')} ₽`;
                list.appendChild(item);
            });
            list.style.display = 'block';
        }, 250);
    });

    document.addEventListener('click', function (e) {
        if (!list.contains(e.target) && e.target !== input) {
            list.style.display = 'none';
        }
    });
}

// ---------- Динамический пересчёт способов доставки ----------
function initDeliveryMethodsAjax() {
    const zoneSelect = document.getElementById('delivery-zone-select');
    const methodsContainer = document.getElementById('delivery-methods-container');
    if (!zoneSelect || !methodsContainer) return;

    async function refreshMethods() {
        const settlementId = zoneSelect.value;
        if (!settlementId) return;

        const isWinter = document.getElementById('is-winter-season')?.checked ?? false;
        const wind = document.getElementById('wind-speed')?.value ?? 0;
        const visibility = document.getElementById('visibility')?.value ?? 10;

        methodsContainer.innerHTML = '<div class="text-muted">Загрузка...</div>';

        const response = await fetch(`/api/delivery-methods?settlementId=${settlementId}&isWinterSeason=${isWinter}&windSpeedMs=${wind}&visibilityKm=${visibility}`);
        if (!response.ok) {
            methodsContainer.innerHTML = '<div class="alert alert-danger">Не удалось загрузить способы доставки</div>';
            return;
        }

        const methods = await response.json();
        methodsContainer.innerHTML = '';
        methods.forEach(m => {
            const item = document.createElement('div');
            item.className = 'list-group-item d-flex justify-content-between align-items-center';
            item.innerHTML = `
                <div>
                    <strong>${m.methodName}</strong> (${m.methodType})<br />
                    <small class="text-muted">${m.reason}</small>
                </div>
                <div>
                    ${m.isAvailable
                        ? `<span class="badge bg-success">${m.estimatedDaysMin}–${m.estimatedDaysMax} дн.</span>`
                        : `<span class="badge bg-secondary">недоступно</span>`}
                </div>
            `;
            methodsContainer.appendChild(item);
        });
    }

    zoneSelect.addEventListener('change', refreshMethods);
    document.getElementById('is-winter-season')?.addEventListener('change', refreshMethods);
    document.getElementById('wind-speed')?.addEventListener('change', refreshMethods);
    document.getElementById('visibility')?.addEventListener('change', refreshMethods);
}

// ---------- Toast ----------
function showToast(message) {
    const toast = document.createElement('div');
    toast.className = 'toast align-items-center text-bg-primary border-0 position-fixed bottom-0 end-0 m-3';
    toast.style.zIndex = '9999';
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">${message}</div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
    `;
    document.body.appendChild(toast);
    const bsToast = new bootstrap.Toast(toast, { delay: 2500 });
    bsToast.show();
}