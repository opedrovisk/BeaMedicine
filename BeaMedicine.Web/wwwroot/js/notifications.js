/* Sino de notificações do BeaMedicine.
   Insere o sino no menu (.dash-nav__user) e consulta api/notifications a cada 60s. */
(function () {
    const API = 'https://localhost:7001/api/notifications';

    function getAuth() {
        const raw = localStorage.getItem('beaMedicine.auth') || sessionStorage.getItem('beaMedicine.auth');
        try { return raw ? JSON.parse(raw) : null; } catch (e) { return null; }
    }

    function esc(text) {
        const div = document.createElement('div');
        div.textContent = text == null ? '' : String(text);
        return div.innerHTML;
    }

    function formatDate(iso) {
        return new Date(iso).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' });
    }

    function init() {
        const auth = getAuth();
        if (!auth || !auth.accessToken) return;

        const host = document.querySelector('.dash-nav__user');
        if (!host || host.querySelector('.notif')) return;

        const headers = { Authorization: 'Bearer ' + auth.accessToken, Accept: 'application/json' };

        const wrap = document.createElement('div');
        wrap.className = 'notif';
        wrap.innerHTML =
            '<button type="button" class="notif__btn" aria-label="Notificações"><i class="ri-notification-3-line"></i>' +
            '<span class="notif__badge" style="display:none"></span></button>' +
            '<div class="notif__panel" style="display:none"></div>';
        host.insertBefore(wrap, host.firstChild);

        const btn = wrap.querySelector('.notif__btn');
        const badge = wrap.querySelector('.notif__badge');
        const panel = wrap.querySelector('.notif__panel');

        function render(data) {
            badge.style.display = data.unread > 0 ? 'block' : 'none';
            badge.textContent = data.unread > 99 ? '99+' : data.unread;

            const head = '<div class="notif__head"><span>Notificações</span>' +
                (data.unread > 0 ? '<button type="button" class="notif__readall">Marcar como lidas</button>' : '') + '</div>';

            const body = data.items.length === 0
                ? '<div class="notif__empty">Nenhuma notificação por enquanto.</div>'
                : data.items.map(function (n) {
                    return '<div class="notif__item' + (n.isRead ? '' : ' notif__item--unread') + '">' +
                        '<p class="notif__title">' + esc(n.title) + '</p>' +
                        '<p class="notif__msg">' + esc(n.message) + '</p>' +
                        '<span class="notif__time">' + formatDate(n.createdAtUtc) + '</span></div>';
                }).join('');

            panel.innerHTML = head + body;

            const readAll = panel.querySelector('.notif__readall');
            if (readAll) {
                readAll.addEventListener('click', async function () {
                    try {
                        await fetch(API + '/read-all', { method: 'POST', headers: headers });
                        await load();
                    } catch (e) { }
                });
            }
        }

        async function load() {
            try {
                const response = await fetch(API, { headers: headers });
                if (!response.ok) return;
                render(await response.json());
            } catch (e) { }
        }

        btn.addEventListener('click', function (event) {
            event.stopPropagation();
            panel.style.display = panel.style.display === 'none' ? 'block' : 'none';
        });

        document.addEventListener('click', function (event) {
            if (!wrap.contains(event.target)) panel.style.display = 'none';
        });

        load();
        setInterval(load, 60000);
    }

    function start() {
        // espera o Vue montar o menu
        let tries = 0;
        const timer = setInterval(function () {
            tries++;
            if (document.querySelector('.dash-nav__user')) {
                clearInterval(timer);
                init();
            } else if (tries > 50) {
                clearInterval(timer);
            }
        }, 200);
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', start);
    else start();
})();
