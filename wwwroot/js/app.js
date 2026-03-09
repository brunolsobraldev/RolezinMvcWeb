// =========================================================================
// ROLEZIN - Main Application Logic
// =========================================================================

document.addEventListener('DOMContentLoaded', () => {
    // 0. Login & Landing Page Logic
    const loginForm = document.getElementById('login-form');
    const registerForm = document.getElementById('register-form');
    const goToRegisterBtn = document.getElementById('go-to-register');
    const goToLoginBtn = document.getElementById('go-to-login');

    const landingPage = document.getElementById('landing-page');
    const mainAppWrapper = document.getElementById('main-app-wrapper');

    // Auth Modal Logic
    const authModal = document.getElementById('auth-modal');
    const authTriggers = document.querySelectorAll('.auth-trigger-btn');
    const closeAuthBtn = document.getElementById('close-auth');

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
            if (e.target === authModal) {
                closeAuth();
            }
        });
    }

    // Toggle forms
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

    // Common function to mock auth and enter app
    const mockAuthAndEnterApp = (formElement, loadingText) => {
        // Add a small loading state to the button
        const submitBtn = formElement.querySelector('.form-submit, button[type="submit"]');
        const originalText = submitBtn.innerHTML;
        submitBtn.innerHTML = `<i class="ph ph-spinner-gap ph-spin"></i> ${loadingText}`;
        submitBtn.style.opacity = '0.7';
        submitBtn.disabled = true;

        // Mock authentication delay (0.8s)
        setTimeout(() => {
            // Fade out auth modal and landing page entirely
            if (authModal) authModal.classList.remove('active');
            landingPage.style.animation = 'none';
            landingPage.style.opacity = '0';
            landingPage.style.transition = 'opacity 0.5s ease-out';

            setTimeout(() => {
                if (authModal) authModal.classList.add('hidden');
                landingPage.classList.remove('active');
                landingPage.classList.add('hidden');

                // Show Main App if present
                if (mainAppWrapper) {
                    mainAppWrapper.classList.remove('hidden');
                    // Small delay to allow CSS display:block to trigger before animating opacity
                    setTimeout(() => {
                        mainAppWrapper.style.animation = 'fadeIn 0.6s ease-out forwards';

                        // Initialize map if we load into it directly (unlikely, but safe)
                        const activeNav = document.querySelector('.nav-item.active');
                        if (activeNav && activeNav.dataset.view === 'map') {
                            initMap();
                        }
                    }, 50);
                }
            }, 500); // Wait for fade out
        }, 800);
    };

    if (loginForm) {
        loginForm.addEventListener('submit', (e) => {
            e.preventDefault(); // Prevent page reload
            mockAuthAndEnterApp(loginForm, 'Entrando...');
        });
    }

    if (registerForm) {
        registerForm.addEventListener('submit', (e) => {
            e.preventDefault(); // Prevent page reload
            mockAuthAndEnterApp(registerForm, 'Criando Conta...');
        });
    }

    // 0.2 Smooth Scrolling for Landing Page Links
    document.querySelectorAll('.landing-nav-links a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('href');
            const targetElement = document.querySelector(targetId);
            if (targetElement) {
                // Calculate position relative to window
                const topPos = targetElement.getBoundingClientRect().top + window.scrollY;

                window.scrollTo({
                    top: topPos - 80, // 80px offset for sticky navbar
                    behavior: 'smooth'
                });
            }
        });
    });

    // 0.5 Theme Switcher Logic
    const themeToggleBtn = document.getElementById('theme-toggle');
    if (themeToggleBtn) {
        const themeIcon = themeToggleBtn.querySelector('i');
        const themeText = themeToggleBtn.querySelector('span');
        const body = document.body;

        const currentTheme = localStorage.getItem('rolezin-theme') || 'dark-theme';
        if (currentTheme === 'light-theme') {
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

    // 1. Navigation & View Toggling
    const navItems = document.querySelectorAll('[data-view]');
    const viewSections = document.querySelectorAll('.view-section');

    // Feed filters
    const filterBtns = document.querySelectorAll('.filter-btn');

    // Initialize Map variable
    let map = null;

    // View Switcher logic
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();

            // Remove active from all nav items
            navItems.forEach(nav => nav.classList.remove('active'));
            // Add active to clicked nav item
            item.classList.add('active');

            const targetViewId = `view-${item.dataset.view}`;
            const targetView = document.getElementById(targetViewId);

            // Hide all views except target
            viewSections.forEach(section => {
                if (section.id !== targetViewId) {
                    section.classList.remove('active');
                    setTimeout(() => {
                        if (!section.classList.contains('active')) {
                            section.classList.add('hidden');
                        }
                    }, 300); // transition duration
                }
            });

            if (targetView) {
                targetView.classList.remove('hidden');
                // Small trick to ensure display: flex applies before opacity animates
                setTimeout(() => targetView.classList.add('active'), 10);

                // If it's the map view, initialize/resize map
                if (item.dataset.view === 'map') {
                    initMap();
                }
            }
        });
    });

    // Filter Buttons logic
    filterBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            filterBtns.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');

            // Here we would normally trigger a fetch/filter of the feed
            const feedContainer = document.querySelector('.feed-container');
            feedContainer.style.opacity = '0.5';
            setTimeout(() => {
                feedContainer.style.opacity = '1';
            }, 300);
        });
    });

    // 2. Map Initialization (Leaflet)
    function initMap() {
        const mapContainer = document.getElementById('map-container');
        if (!mapContainer) return;

        if (!map) {
            // Default center: São Paulo (as an example for a big urban center)
            map = L.map('map-container').setView([-23.5505, -46.6333], 13);

            // Inicializando o visual do mapa (Tiles/Camadas)
            // Aqui estamos consumindo o provedor de Mapas CARTO, usando o estilo 'Dark Matter' 
            // que já vem pronto com cores escuras e neutras para combinar com o Dark Theme do nosso site.
            // A API base por trás é do OpenStreetMap (código aberto).
            L.tileLayer('https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}{r}.png', {
                attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors &copy; <a href="https://carto.com/attributions">CARTO</a>',
                subdomains: 'abcd',
                maxZoom: 20
            }).addTo(map);

            // Adição de pins (marcadores) no mapa usando dados mockados
            // Definimos as coordenadas (lat, lng), nome do local e emoji que aparecerá dentro do pino
            const mockLocations = [
                { lat: -23.5505, lng: -46.6333, name: "Bar do Zé", type: "places", emoji: "🍻", title: "Bar Secreto" },
                { lat: -23.5580, lng: -46.6596, name: "MASP", type: "places", emoji: "🏛️", title: "Museu de Arte Moderna" },
                { lat: -23.5410, lng: -46.6450, name: "Samba da Praça", type: "events", emoji: "🎶", title: "Música ao Vivo (Gratuito)" },
                { lat: -23.5615, lng: -46.6560, name: "A Casa do Porco", type: "places", emoji: "🍖", title: "Gastronomia (Lotação Máxima)" },
                { lat: -23.5567, lng: -46.6880, name: "Beco do Batman", type: "places", emoji: "🎨", title: "Arte de Rua & Picos Instagramáveis" },
                { lat: -23.5874, lng: -46.6576, name: "Parque Ibirapuera", type: "places", emoji: "🌳", title: "Lugar para piquenique e skate" },
                { lat: -23.5435, lng: -46.6295, name: "Mercado Municipal", type: "places", emoji: "🥪", title: "Sanduíche de Mortadela Clássico!" },
                { lat: -23.5478, lng: -46.6420, name: "Tokyo SP", type: "events", emoji: "🎤", title: "Noite de Karaokê (Promoção)" },
                { lat: -23.5350, lng: -46.6275, name: "Pinacoteca", type: "places", emoji: "🖼️", title: "Exposição de Arte Contemporânea" }
            ];

            mockLocations.forEach(loc => {
                // Determine color based on type
                const color = loc.type === 'places' ? '#ffb703' : '#f15bb5';

                // Create custom icon
                const customIcon = L.divIcon({
                    className: 'custom-map-marker',
                    html: `<div style="background-color: ${color}; width: 30px; height: 30px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 16px; box-shadow: 0 0 10px ${color}; border: 2px solid white;">${loc.emoji}</div>`,
                    iconSize: [30, 30],
                    iconAnchor: [15, 15]
                });

                L.marker([loc.lat, loc.lng], { icon: customIcon })
                    .addTo(map)
                    .bindPopup(`<b>${loc.name}</b><br>${loc.title}`);
            });
        } else {
            // Important: map must be invalidated when container size changes (which happens when switching views)
            setTimeout(() => {
                map.invalidateSize();
            }, 100);
        }
    }

    // 3. Render Mock Feed Data
    renderMockFeed();

    function renderMockFeed() {
        const feedContainer = document.querySelector('.feed-container');
        if (!feedContainer) return; // Guard for Landing Page

        const mockPosts = [
            {
                id: 1,
                author: { name: "Camila Moura", handle: "camilam", avatar: "https://ui-avatars.com/api/?name=Camila+Moura&background=random" },
                type: "places",
                typeLabel: "LUGAR",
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
                type: "events",
                typeLabel: "EVENTO HOJE",
                tags: ["#karaoke", "#barato"],
                title: "Noite de Karaokê Indie no Tokyo",
                text: "Galera, tá rolando promoção de drinks em dobro até as 22h! O som tá incrível e tem pouca fila pro palco principal. Cheguem cedo!",
                images: ["https://images.unsplash.com/photo-1516450360452-9312f5e86fc7?auto=format&fit=crop&w=800&q=80"],
                meta: { rating: "N/A", price: "$", distance: "500m" },
                engagement: { likes: 128, comments: 45, saved: 12 },
                time: "Agora"
            }
        ];

        feedContainer.innerHTML = ''; // clear loader

        mockPosts.forEach(post => {
            const typeClass = post.type === 'places' ? 'bg-places' : 'bg-events';
            const specialTagHtml = post.specialTag ? `<span class="post-special-tag">${post.specialTag}</span>` : '';

            const tagsHtml = post.tags.map(tag => `<span class="post-hash">${tag}</span>`).join('');

            const imagesHtml = post.images.map(img => `<img src="${img}" alt="Fotos do local" class="post-image">`).join('');

            const postHtml = `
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
                        <div class="post-tags-container">
                            ${tagsHtml}
                        </div>
                    </div>

                    <div class="post-media">
                        ${imagesHtml}
                    </div>
                    
                    <div class="post-footer">
                        <div class="post-meta-details">
                            ${post.meta.rating !== 'N/A' ? `<span class="meta-item"><i class="ph-fill ph-star text-places"></i> ${post.meta.rating}</span>` : ''}
                            <span class="meta-item"><i class="ph ph-wallet"></i> ${post.meta.price}</span>
                            <span class="meta-item"><i class="ph ph-map-pin"></i> ${post.meta.distance}</span>
                        </div>
                        
                        <div class="post-actions">
                            <button class="action-btn"><i class="ph ph-heart"></i> ${post.engagement.likes}</button>
                            <button class="action-btn"><i class="ph ph-chat-circle"></i> ${post.engagement.comments}</button>
                            <button class="action-btn save-btn"><i class="ph ph-bookmark-simple"></i> ${post.engagement.saved}</button>
                        </div>
                    </div>
                </article>
            `;

            feedContainer.innerHTML += postHtml;
        });
    }

    // 4. Profile Tabs Logic
    const profileTabs = document.querySelectorAll('.profile-tab');
    const tabContents = document.querySelectorAll('.tab-content');
    if (profileTabs.length > 0) {
        profileTabs.forEach(tab => {
            tab.addEventListener('click', () => {
                // Remove active from all tabs
                profileTabs.forEach(t => t.classList.remove('active'));
                // Add active to clicked tab
                tab.classList.add('active');

                // Hide all tab content
                tabContents.forEach(content => {
                    content.classList.remove('active');
                    content.classList.add('hidden');
                });

                // Show target content
                const targetId = `tab-${tab.dataset.tab}`;
                const targetContent = document.getElementById(targetId);
                if (targetContent) {
                    targetContent.classList.remove('hidden');
                    setTimeout(() => targetContent.classList.add('active'), 10);
                }
            });
        });
    }

    // 5. New Post / Rolê Dynamic Form Logic
    const btnAddRoleItem = document.getElementById('btn-add-role-item');
    const roleItemsContainer = document.getElementById('role-items-container');
    let roleItemCount = 0;

    if (btnAddRoleItem && roleItemsContainer) {
        // Automatically add the first item when opening the view
        const newPostNavBtn = document.querySelector('[data-view="newpost"]');
        if (newPostNavBtn) {
            newPostNavBtn.addEventListener('click', () => {
                if (roleItemCount === 0) {
                    addRoleItemForm();
                }
            });
        }

        btnAddRoleItem.addEventListener('click', () => {
            addRoleItemForm();
        });
    }

    function addRoleItemForm() {
        roleItemCount++;
        const itemId = `role-item-${roleItemCount}`;

        const roleItemHtml = `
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

                    <!-- Upload Placeholder -->
                    <div class="upload-zone" style="margin-top: 10px;">
                        <i class="ph ph-image"></i>
                        <p>Arraste fotos ou clique para adicionar mídia (Midia)</p>
                    </div>
                </div>
            </div>
        `;

        roleItemsContainer.insertAdjacentHTML('beforeend', roleItemHtml);
    }

    // Handle Cancel / Submit mocks
    const btnCancel = document.querySelector('.form-cancel');
    const btnSubmit = document.querySelector('.form-submit');

    if (btnCancel) {
        btnCancel.addEventListener('click', () => {
            // reset form and go feed
            document.querySelector('[data-view="feed"]').click();
        });
    }

    if (btnSubmit) {
        btnSubmit.addEventListener('click', () => {
            // Mock submission
            btnSubmit.innerHTML = '<i class="ph ph-spinner ph-spin"></i> Publicando...';
            setTimeout(() => {
                alert('Rolê publicado com sucesso na base de dados (Mock)!');
                btnSubmit.innerHTML = 'Publicar Rolê 🚀';

                // Clear fields
                document.getElementById('post-title').value = '';
                document.getElementById('post-desc').value = '';
                roleItemsContainer.innerHTML = '';
                roleItemCount = 0;

                // Return to feed
                document.querySelector('[data-view="feed"]').click();
            }, 1000);
        });
    }
});
