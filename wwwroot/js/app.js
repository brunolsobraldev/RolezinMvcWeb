// =========================================================================
// ROLEZIN - Main Application Logic
// =========================================================================

document.addEventListener('DOMContentLoaded', () => {

    // =========================================================================
    // 0. AUTH & LANDING PAGE
    // =========================================================================

    const loginForm      = document.getElementById('login-form');
    const registerForm   = document.getElementById('register-form');
    const goToRegisterBtn = document.getElementById('go-to-register');
    const goToLoginBtn   = document.getElementById('go-to-login');
    const landingPage    = document.getElementById('landing-page');
    const mainAppWrapper = document.getElementById('main-app-wrapper');
    const authModal      = document.getElementById('auth-modal');
    const authTriggers   = document.querySelectorAll('.auth-trigger-btn');
    const closeAuthBtn   = document.getElementById('close-auth');

    // Abrir/fechar modal de auth
    if (authModal) {
        authTriggers.forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();
                authModal.classList.remove('hidden');
                setTimeout(() => authModal.classList.add('active'), 10);
            });
        });

        const closeAuth = () => {
            authModal.classList.remove('active');
            setTimeout(() => authModal.classList.add('hidden'), 300);
        };

        if (closeAuthBtn) {
            closeAuthBtn.addEventListener('click', (e) => {
                e.preventDefault();
                closeAuth();
            });
        }

        authModal.addEventListener('click', (e) => {
            if (e.target === authModal) closeAuth();
        });
    }

    // Alternar login ↔ cadastro
    if (goToRegisterBtn && goToLoginBtn) {
        goToRegisterBtn.addEventListener('click', (e) => {
            e.preventDefault();
            loginForm.style.display = 'none';
            registerForm.style.display = 'block';
        });
        goToLoginBtn.addEventListener('click', (e) => {
            e.preventDefault();
            registerForm.style.display = 'none';
            loginForm.style.display = 'block';
        });
    }

    // Mock de autenticação e entrada no app
    const mockAuthAndEnterApp = (formElement, loadingText) => {
        const submitBtn = formElement.querySelector('.form-submit, button[type="submit"]');
        submitBtn.innerHTML = `<i class="ph ph-spinner-gap ph-spin"></i> ${loadingText}`;
        submitBtn.style.opacity = '0.7';
        submitBtn.disabled = true;

        setTimeout(() => {
            if (authModal) authModal.classList.remove('active');
            landingPage.style.animation = 'none';
            landingPage.style.opacity = '0';
            landingPage.style.transition = 'opacity 0.5s ease-out';

            setTimeout(() => {
                if (authModal) authModal.classList.add('hidden');
                landingPage.classList.remove('active');
                landingPage.classList.add('hidden');

                mainAppWrapper.classList.remove('hidden');
                setTimeout(() => {
                    mainAppWrapper.style.animation = 'fadeIn 0.6s ease-out forwards';
                    const activeNav = document.querySelector('.nav-item.active');
                    if (activeNav && activeNav.dataset.view === 'map') initMap();
                }, 50);
            }, 500);
        }, 800);
    };

    if (loginForm) {
        loginForm.addEventListener('submit', (e) => {
            e.preventDefault();
            mockAuthAndEnterApp(loginForm, 'Entrando...');
        });
    }

    if (registerForm) {
        registerForm.addEventListener('submit', (e) => {
            e.preventDefault();
            mockAuthAndEnterApp(registerForm, 'Criando Conta...');
        });
    }

    // =========================================================================
    // 0.2 SMOOTH SCROLL NA LANDING
    // =========================================================================

    document.querySelectorAll('.landing-nav-links a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetEl = document.querySelector(this.getAttribute('href'));
            if (targetEl) {
                const scrollContainer = document.querySelector('.landing-container');
                const topPos = targetEl.getBoundingClientRect().top + scrollContainer.scrollTop - scrollContainer.getBoundingClientRect().top;
                scrollContainer.scrollTo({ top: topPos - 80, behavior: 'smooth' });
            }
        });
    });

    // =========================================================================
    // 0.5 TEMA CLARO / ESCURO
    // =========================================================================

    const themeToggleBtn = document.getElementById('theme-toggle');
    if (themeToggleBtn) {
        const themeIcon = themeToggleBtn.querySelector('i');
        const themeText = themeToggleBtn.querySelector('span');
        const body = document.body;

        if ((localStorage.getItem('rolezin-theme') || 'dark-theme') === 'light-theme') {
            body.classList.replace('dark-theme', 'light-theme');
            themeIcon.classList.replace('ph-sun', 'ph-moon');
            themeText.textContent = 'Modo Escuro';
        }

        themeToggleBtn.addEventListener('click', (e) => {
            e.preventDefault();
            if (body.classList.contains('light-theme')) {
                body.classList.replace('light-theme', 'dark-theme');
                localStorage.setItem('rolezin-theme', 'dark-theme');
                themeIcon.classList.replace('ph-moon', 'ph-sun');
                themeText.textContent = 'Modo Claro';
            } else {
                body.classList.replace('dark-theme', 'light-theme');
                localStorage.setItem('rolezin-theme', 'light-theme');
                themeIcon.classList.replace('ph-sun', 'ph-moon');
                themeText.textContent = 'Modo Escuro';
            }
        });
    }

    // =========================================================================
    // 1. NAVEGAÇÃO ENTRE VIEWS
    // =========================================================================

    const navItems     = document.querySelectorAll('[data-view]');
    const viewSections = document.querySelectorAll('.view-section');
    let map = null;

    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();

            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');

            const targetViewId = `view-${item.dataset.view}`;
            const targetView   = document.getElementById(targetViewId);

            viewSections.forEach(section => {
                if (section.id !== targetViewId) {
                    section.classList.remove('active');
                    setTimeout(() => {
                        if (!section.classList.contains('active')) section.classList.add('hidden');
                    }, 300);
                }
            });

            if (targetView) {
                targetView.classList.remove('hidden');
                setTimeout(() => targetView.classList.add('active'), 10);
                if (item.dataset.view === 'map') initMap();
            }
        });
    });

    // =========================================================================
    // 2. FILTROS DO FEED PRINCIPAL
    // =========================================================================

    const filterBtns = document.querySelectorAll('.filter-btn');
    filterBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            filterBtns.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            const feedContainer = document.querySelector('#view-feed .feed-container');
            feedContainer.style.opacity = '0.5';
            setTimeout(() => feedContainer.style.opacity = '1', 300);
        });
    });

    // =========================================================================
    // 3. MAPA (LEAFLET)
    // =========================================================================

    function initMap() {
        if (!map) {
            map = L.map('map-container').setView([-23.5505, -46.6333], 13);
            L.tileLayer('https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}{r}.png', {
                attribution: '&copy; OpenStreetMap contributors &copy; CARTO',
                subdomains: 'abcd',
                maxZoom: 20
            }).addTo(map);

            const mockLocations = [
                { lat: -23.5505, lng: -46.6333, name: "Bar do Zé",      type: "places", emoji: "🍻", title: "Bar Secreto" },
                { lat: -23.5580, lng: -46.6596, name: "MASP",           type: "places", emoji: "🏛️", title: "Museu" },
                { lat: -23.5410, lng: -46.6450, name: "Samba na Praça", type: "events", emoji: "🎶", title: "Roda de Samba" }
            ];

            mockLocations.forEach(loc => {
                const color = loc.type === 'places' ? '#ffb703' : '#f15bb5';
                const customIcon = L.divIcon({
                    className: 'custom-map-marker',
                    html: `<div style="background-color:${color};width:30px;height:30px;border-radius:50%;display:flex;align-items:center;justify-content:center;font-size:16px;box-shadow:0 0 10px ${color};border:2px solid white;">${loc.emoji}</div>`,
                    iconSize: [30, 30],
                    iconAnchor: [15, 15]
                });
                L.marker([loc.lat, loc.lng], { icon: customIcon })
                    .addTo(map)
                    .bindPopup(`<b>${loc.name}</b><br>${loc.title}`);
            });
        } else {
            setTimeout(() => map.invalidateSize(), 100);
        }
    }

    // =========================================================================
    // 4. FEED PRINCIPAL
    // =========================================================================

    renderMockFeed();

    function renderMockFeed() {
        const feedContainer = document.querySelector('#view-feed .feed-container');

        const mockPosts = [
            {
                id: 1,
                author: { name: "Camila Moura", handle: "camilam", avatar: "https://ui-avatars.com/api/?name=Camila+Moura&background=random" },
                type: "places", typeLabel: "LUGAR",
                tags: ["#petfriendly", "#drinks"],
                specialTag: "Rolê",
                title: "A Casa do Porco - Experiência Única!",
                text: "Finalmente consegui ir! Fila de 1h mas valeu cada segundo. O menu degustação é uma viagem. Recomendo pra ir com tempo e grana. O ambiente é incrível.",
                images: ["https://images.unsplash.com/photo-1514933651103-005eec06c04b?auto=format&fit=crop&w=800&q=80"],
                meta: { rating: "4.9", price: "$$$", distance: "2km" },
                engagement: { likes: 342, comments: 28, saved: 105 },
                time: "Há 2 horas"
            },
            {
                id: 2,
                author: { name: "Pedro Silva", handle: "pedros", avatar: "https://ui-avatars.com/api/?name=Pedro+Silva&background=random" },
                type: "events", typeLabel: "EVENTO HOJE",
                tags: ["#karaoke", "#barato"],
                title: "Noite de Karaokê Indie no Tokyo",
                text: "Galera, tá rolando promoção de drinks em dobro até as 22h! O som tá incrível e tem pouca fila pro palco principal. Cheguem cedo!",
                images: ["https://images.unsplash.com/photo-1516450360452-9312f5e86fc7?auto=format&fit=crop&w=800&q=80"],
                meta: { rating: "N/A", price: "$", distance: "500m" },
                engagement: { likes: 128, comments: 45, saved: 12 },
                time: "Agora"
            }
        ];

        feedContainer.innerHTML = '';
        mockPosts.forEach(post => {
            feedContainer.insertAdjacentHTML('beforeend', buildPostCard(post));
        });
    }

    // Função reutilizável para montar um post card (usada no feed e nos salvos)
    function buildPostCard(post) {
        const typeClass      = post.type === 'places' ? 'bg-places' : 'bg-events';
        const specialTagHtml = post.specialTag ? `<span class="post-special-tag">${post.specialTag}</span>` : '';
        const tagsHtml       = post.tags.map(tag => `<span class="post-hash">${tag}</span>`).join('');
        const imagesHtml     = post.images.map(img => `<img src="${img}" alt="Imagem do post" class="post-image">`).join('');
        const ratingHtml     = post.meta.rating !== 'N/A'
            ? `<span class="meta-item"><i class="ph-fill ph-star text-places"></i> ${post.meta.rating}</span>` : '';
        const savedClass     = post.isSaved ? 'saved' : '';
        const savedIcon      = post.isSaved ? 'ph-fill ph-bookmark-simple' : 'ph ph-bookmark-simple';

        return `
            <article class="post-card glass-panel">
                <div class="post-header">
                    <div class="post-author">
                        <img src="${post.author.avatar}" alt="${post.author.name}" class="avatar">
                        <div class="author-info">
                            <span class="author-name">${post.author.name}</span>
                            <span class="author-handle">@${post.author.handle} · ${post.time}</span>
                        </div>
                    </div>
                    <div class="post-badges">
                        ${specialTagHtml}
                        <span class="badge ${typeClass}">${post.typeLabel}</span>
                    </div>
                </div>
                <div class="post-content">
                    <h3 class="post-title">${post.title}</h3>
                    <p class="post-text">${post.text}</p>
                    <div class="post-tags-container">${tagsHtml}</div>
                </div>
                <div class="post-media">${imagesHtml}</div>
                <div class="post-footer">
                    <div class="post-meta-details">
                        ${ratingHtml}
                        <span class="meta-item"><i class="ph ph-wallet"></i> ${post.meta.price}</span>
                        <span class="meta-item"><i class="ph ph-map-pin"></i> ${post.meta.distance}</span>
                    </div>
                    <div class="post-actions">
                        <button class="action-btn"><i class="ph ph-heart"></i> ${post.engagement.likes}</button>
                        <button class="action-btn"><i class="ph ph-chat-circle"></i> ${post.engagement.comments}</button>
                        <button class="action-btn save-btn ${savedClass}" title="${post.isSaved ? 'Remover dos salvos' : 'Salvar'}">
                            <i class="${savedIcon}"></i> ${post.engagement.saved}
                        </button>
                    </div>
                </div>
            </article>
        `;
    }

    // =========================================================================
    // 5. MEUS ROTEIROS
    // =========================================================================

    renderMockRoteiros();

    function renderMockRoteiros() {
        const container = document.getElementById('roteiros-container');
        if (!container) return;

        const mockRoteiros = [
            {
                id: 1,
                title: 'Sexta Épica na Augusta',
                desc: 'O roteiro clássico: esquenta no boteco, jantar no japonês e balada até o sol nascer.',
                cover: 'https://images.unsplash.com/photo-1516450360452-9312f5e86fc7?auto=format&fit=crop&w=800&q=80',
                status: 'publico',
                paradas: ['Bar do Alemão', 'Sushi Kazan', 'Club Clash'],
                totalParadas: 3,
                likes: 87,
                date: '08 Mar 2026',
            },
            {
                id: 2,
                title: 'Domingo Cultural no Centro',
                desc: 'MASP, Pinacoteca e um almoço incrível na região da Liberdade.',
                cover: 'https://images.unsplash.com/photo-1512453979798-5ea266f8880c?auto=format&fit=crop&w=800&q=80',
                status: 'publico',
                paradas: ['MASP', 'Pinacoteca', 'Restaurante Goshoku'],
                totalParadas: 3,
                likes: 54,
                date: '02 Mar 2026',
            },
            {
                id: 3,
                title: 'Aniversário da Carol',
                desc: 'Roteiro surpresa pra Carol: jantar secreto e depois karaokê com a galera.',
                cover: 'https://images.unsplash.com/photo-1530103862676-de8c9debad1d?auto=format&fit=crop&w=800&q=80',
                status: 'privado',
                paradas: ['Restaurante Cantaloup', 'KaraoKê Tokyo'],
                totalParadas: 2,
                likes: 0,
                date: '15 Mar 2026',
            },
        ];

        container.innerHTML = '';

        if (mockRoteiros.length === 0) {
            container.innerHTML = `
                <div class="empty-state">
                    <i class="ph ph-map-trifold"></i>
                    <h3>Nenhum roteiro ainda</h3>
                    <p>Crie seu primeiro roteiro e compartilhe com a galera!</p>
                    <button class="btn btn-primary" data-view="newpost">
                        <i class="ph ph-plus"></i> Criar Roteiro
                    </button>
                </div>
            `;
            return;
        }

        mockRoteiros.forEach(roteiro => {
            const paradasVisiveis = roteiro.paradas.slice(0, 3);
            const paradasExtras   = roteiro.totalParadas - paradasVisiveis.length;
            const paradasHtml     = paradasVisiveis.map(p => `<li><i class="ph-fill ph-map-pin"></i> ${p}</li>`).join('');
            const extraHtml       = paradasExtras > 0
                ? `<li class="parada-extra"><i class="ph ph-plus-circle"></i> +${paradasExtras} locais</li>` : '';
            const statusLabel = roteiro.status === 'publico' ? 'Público' : 'Privado';
            const statusClass = roteiro.status === 'publico' ? 'publico' : 'privado';
            const statusIcon  = roteiro.status === 'publico' ? 'ph-globe' : 'ph-lock';
            const likesHtml   = roteiro.status === 'publico'
                ? `<span><i class="ph ph-heart"></i> ${roteiro.likes}</span>` : '';

            container.insertAdjacentHTML('beforeend', `
                <article class="roteiro-card glass-panel">
                    <div class="roteiro-cover">
                        <img src="${roteiro.cover}" alt="${roteiro.title}">
                        <div class="roteiro-cover-overlay"></div>
                        <div class="roteiro-cover-badges">
                            <span class="roteiro-status-badge ${statusClass}">
                                <i class="ph ${statusIcon}"></i> ${statusLabel}
                            </span>
                        </div>
                    </div>
                    <div class="roteiro-body">
                        <h3 class="roteiro-title">${roteiro.title}</h3>
                        <p class="roteiro-desc">${roteiro.desc}</p>
                        <ul class="roteiro-paradas">
                            ${paradasHtml}
                            ${extraHtml}
                        </ul>
                    </div>
                    <div class="roteiro-footer">
                        <div class="roteiro-meta">
                            <span><i class="ph ph-calendar-blank"></i> ${roteiro.date}</span>
                            ${likesHtml}
                        </div>
                        <div class="roteiro-actions">
                            <button class="roteiro-action-btn" title="Editar"><i class="ph ph-pencil-simple"></i></button>
                            <button class="roteiro-action-btn" title="Compartilhar"><i class="ph ph-share-network"></i></button>
                            <button class="roteiro-action-btn" title="Excluir"><i class="ph ph-trash"></i></button>
                        </div>
                    </div>
                </article>
            `);
        });

        // Botão "Novo Rolê" dentro do header da seção
        const btnNovoRoteiro = document.getElementById('btn-novo-roteiro');
        if (btnNovoRoteiro) {
            btnNovoRoteiro.addEventListener('click', () => {
                document.querySelector('[data-view="newpost"]').click();
            });
        }
    }

    // =========================================================================
    // 6. SALVOS
    // =========================================================================

    const mockSalvos = [
        {
            id: 10,
            author: { name: 'Julia Ferreira', handle: 'juliaf', avatar: 'https://ui-avatars.com/api/?name=Julia+Ferreira&background=random' },
            type: 'places', typeLabel: 'LUGAR',
            tags: ['#petfriendly', '#vibes'],
            title: 'Quintal Bar - O melhor pôr do sol de SP',
            text: 'Uma descoberta incrível! Terraço aberto, drinks autorais e aquela vista. Vai com antecedência porque lota.',
            images: ['https://images.unsplash.com/photo-1470337458703-46ad1756a187?auto=format&fit=crop&w=800&q=80'],
            meta: { rating: '4.7', price: '$$', distance: '3km' },
            engagement: { likes: 210, comments: 34, saved: 88 },
            time: 'Há 3 dias',
            isSaved: true,
        },
        {
            id: 11,
            author: { name: 'Rafael Costa', handle: 'rafaelc', avatar: 'https://ui-avatars.com/api/?name=Rafael+Costa&background=random' },
            type: 'events', typeLabel: 'EVENTO',
            tags: ['#jazz', '#ao vivo'],
            title: 'Jazz na Varanda — Todo Sábado',
            text: 'Show ao vivo com entrada franca até 21h. Tem que chegar cedo pra pegar mesa boa. O couvert artístico vale muito.',
            images: ['https://images.unsplash.com/photo-1415201364774-f6f0bb35f28f?auto=format&fit=crop&w=800&q=80'],
            meta: { rating: 'N/A', price: '$', distance: '1.2km' },
            engagement: { likes: 95, comments: 18, saved: 41 },
            time: 'Há 1 semana',
            isSaved: true,
        },
    ];

    renderSavedPosts(mockSalvos);

    // Filtros dos Salvos
    document.querySelectorAll('.saved-filter-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.saved-filter-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            const filter   = btn.dataset.filter;
            const filtered = filter === 'all' ? mockSalvos : mockSalvos.filter(p => p.type === filter);
            renderSavedPosts(filtered);
        });
    });

    function renderSavedPosts(posts) {
        const container = document.getElementById('saved-container');
        if (!container) return;

        if (posts.length === 0) {
            container.innerHTML = `
                <div class="empty-state">
                    <i class="ph ph-bookmark-simple"></i>
                    <h3>Nenhum salvo aqui</h3>
                    <p>Salve posts do feed para encontrá-los facilmente depois.</p>
                </div>
            `;
            return;
        }

        container.innerHTML = '';
        posts.forEach(post => container.insertAdjacentHTML('beforeend', buildPostCard(post)));
    }

    // =========================================================================
    // 7. TABS DO PERFIL
    // =========================================================================

    document.querySelectorAll('.profile-tab').forEach(tab => {
        tab.addEventListener('click', () => {
            document.querySelectorAll('.profile-tab').forEach(t => t.classList.remove('active'));
            tab.classList.add('active');

            document.querySelectorAll('.tab-content').forEach(content => {
                content.classList.remove('active');
                content.classList.add('hidden');
            });

            const targetContent = document.getElementById(`tab-${tab.dataset.tab}`);
            if (targetContent) {
                targetContent.classList.remove('hidden');
                setTimeout(() => targetContent.classList.add('active'), 10);
            }
        });
    });

    // =========================================================================
    // 8. FORMULÁRIO DE NOVO ROLÊ
    // =========================================================================

    const btnAddRoleItem    = document.getElementById('btn-add-role-item');
    const roleItemsContainer = document.getElementById('role-items-container');
    let roleItemCount = 0;

    if (btnAddRoleItem && roleItemsContainer) {
        const newPostNavBtn = document.querySelector('[data-view="newpost"]');
        if (newPostNavBtn) {
            newPostNavBtn.addEventListener('click', () => {
                if (roleItemCount === 0) addRoleItemForm();
            });
        }
        btnAddRoleItem.addEventListener('click', () => addRoleItemForm());
    }

    function addRoleItemForm() {
        roleItemCount++;
        const itemId = `role-item-${roleItemCount}`;

        roleItemsContainer.insertAdjacentHTML('beforeend', `
            <div class="role-item-card" id="${itemId}">
                <div class="role-item-header">
                    <h4><span class="order-badge">${roleItemCount}</span> Parada do Rolê</h4>
                    ${roleItemCount > 1 ? `<button type="button" class="btn-remove-item" onclick="document.getElementById('${itemId}').remove()"><i class="ph ph-trash"></i></button>` : ''}
                </div>
                <div class="form-section" style="padding: 0;">
                    <div class="form-row">
                        <div class="form-group">
                            <label>Buscar Local / Evento</label>
                            <input type="text" class="form-input" placeholder="Ex: MASP, Bar do Zé...">
                        </div>
                        <div class="form-group">
                            <label>Sua Avaliação</label>
                            <div class="star-rating-input">
                                <input type="radio" id="star5-${itemId}" name="rating-${itemId}" value="5"><label for="star5-${itemId}">★</label>
                                <input type="radio" id="star4-${itemId}" name="rating-${itemId}" value="4"><label for="star4-${itemId}">★</label>
                                <input type="radio" id="star3-${itemId}" name="rating-${itemId}" value="3" checked><label for="star3-${itemId}">★</label>
                                <input type="radio" id="star2-${itemId}" name="rating-${itemId}" value="2"><label for="star2-${itemId}">★</label>
                                <input type="radio" id="star1-${itemId}" name="rating-${itemId}" value="1"><label for="star1-${itemId}">★</label>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label>O que achou daqui?</label>
                        <textarea class="form-textarea" placeholder="Conta sua experiência nesse lugar específico..."></textarea>
                    </div>
                    <div class="form-row">
                        <div class="form-group">
                            <label>Quanto Gastou? (R$)</label>
                            <input type="number" class="form-input" placeholder="0.00" step="0.01">
                        </div>
                        <div class="form-group">
                            <label>Lotação</label>
                            <select class="form-input" style="appearance: auto; background: rgba(0,0,0,0.6);">
                                <option value="1">Vazio e tranquilo</option>
                                <option value="2">Movimentado (Ideal)</option>
                                <option value="3">Lotado (Fila)</option>
                            </select>
                        </div>
                    </div>
                    <div class="upload-zone" style="margin-top: 10px;">
                        <i class="ph ph-image"></i>
                        <p>Arraste fotos ou clique para adicionar mídia</p>
                    </div>
                </div>
            </div>
        `);
    }

    // Cancelar / Publicar (mock)
    const btnCancel = document.querySelector('.form-cancel');
    const btnSubmit = document.querySelector('.form-submit');

    if (btnCancel) {
        btnCancel.addEventListener('click', () => {
            document.querySelector('[data-view="feed"]').click();
        });
    }

    if (btnSubmit) {
        btnSubmit.addEventListener('click', () => {
            btnSubmit.innerHTML = '<i class="ph ph-spinner ph-spin"></i> Publicando...';
            setTimeout(() => {
                alert('Rolê publicado com sucesso (Mock)!');
                btnSubmit.innerHTML = 'Publicar Rolê 🚀';
                document.getElementById('post-title').value = '';
                document.getElementById('post-desc').value = '';
                roleItemsContainer.innerHTML = '';
                roleItemCount = 0;
                document.querySelector('[data-view="feed"]').click();
            }, 1000);
        });
    }

});