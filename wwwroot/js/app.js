// =========================================================================
// ROLEZIN - Script Principal da Aplicação (App Logic)
// Este arquivo controla toda a interatividade do site: botões, abas, mapa e formulários.
// =========================================================================

// 'DOMContentLoaded' garante que o Javascript só rode depois que todo o HTML for carregado
document.addEventListener('DOMContentLoaded', () => {

    // ==========================================
    // 0. LÓGICA DE LOGIN & PÁGINA INICIAL (LANDING PAGE)
    // ==========================================
    // Pegamos as referências dos formulários HTML pelos IDs
    const loginForm = document.getElementById('login-form');
    const registerForm = document.getElementById('register-form');
    // Pegamos os botões que alternam entre "Login" e "Cadastro"
    const goToRegisterBtn = document.getElementById('go-to-register');
    const goToLoginBtn = document.getElementById('go-to-login');

    // Referências das "páginas" principais (Landing Page vs App Interno)
    const landingPage = document.getElementById('landing-page');
    const mainAppWrapper = document.getElementById('main-app-wrapper');

    // ==========================================
    // 0.1 MODAL DE AUTENTICAÇÃO (O Popup de Login)
    // ==========================================
    const authModal = document.getElementById('auth-modal');
    // document.querySelectorAll pega TODOS os botões que tenham a classe 'auth-trigger-btn'
    const authTriggers = document.querySelectorAll('.auth-trigger-btn');
    const closeAuthBtn = document.getElementById('close-auth');

    // Se o Modal de Autenticação existir na tela...
    if (authModal) {
        // Para cada botão de "Entrar", adicionamos um evento de clique
        authTriggers.forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault(); // Impede o link de recarregar a página
                authModal.classList.remove('hidden'); // Tira o display: none
                // O setTimeout com 10ms força o navegador a aplicar o "display: flex" ANTES
                // de iniciar a animação de opacidade da classe 'active'
                setTimeout(() => authModal.classList.add('active'), 10);
            });
        });

        // Função reutilizável para fechar o Modal
        const closeAuth = () => {
            authModal.classList.remove('active'); // Inicia a animação de sumir (opacidade 0)
            // Espera 300ms (tempo da transição no CSS) para dar display: none (hidden)
            setTimeout(() => authModal.classList.add('hidden'), 300);
        };

        // Se clicarem no botão de fechar (X), executa a função closeAuth
        if (closeAuthBtn) {
            closeAuthBtn.addEventListener('click', (e) => {
                e.preventDefault();
                closeAuth();
            });
        }

        // Se clicarem fora da caixa do modal (no fundo escuro), também fecha
        authModal.addEventListener('click', (e) => {
            if (e.target === authModal) {
                closeAuth();
            }
        });
    }

    // ==========================================
    // Alternância entre FORMULÁRIO DE LOGIN vs CADASTRO
    // ==========================================
    if (goToRegisterBtn && goToLoginBtn) {
        // Ao clicar em "Criar conta", esconde login e mostra cadastro
        goToRegisterBtn.addEventListener('click', (e) => {
            e.preventDefault();
            loginForm.style.display = 'none';
            registerForm.style.display = 'block';
        });

        // Ao clicar em "Já tenho conta", esconde cadastro e mostra login
        goToLoginBtn.addEventListener('click', (e) => {
            e.preventDefault();
            registerForm.style.display = 'none';
            loginForm.style.display = 'block';
        });
    }

    // ==========================================
    // SIMULAÇÃO DE LOGIN BEM SUCEDIDO
    // Essa função simula a entrada no App após preencher o login.
    // Na vida real, isso aqui faria um fetch/AJAX pro Backend (C#).
    // ==========================================
    const mockAuthAndEnterApp = (formElement, loadingText) => {
        // Pega o botão de submit ("Entrar") dentro do formulário atual
        const submitBtn = formElement.querySelector('.form-submit, button[type="submit"]');
        submitBtn.innerHTML = `<i class="ph ph-spinner-gap ph-spin"></i> ${loadingText}`; // Bota um ícone girando
        submitBtn.style.opacity = '0.7';
        submitBtn.disabled = true; // Desabilita o botão para não clicarem duas vezes

        // Simula uma espera cronometrada da "API" (0.8 segundos)
        setTimeout(() => {
            if (authModal) authModal.classList.remove('active'); // Some com o modal

            // Faz a tela inicial (Landing) desaparecer
            landingPage.style.animation = 'none';
            landingPage.style.opacity = '0';
            landingPage.style.transition = 'opacity 0.5s ease-out';

            setTimeout(() => {
                if (authModal) authModal.classList.add('hidden');
                landingPage.classList.remove('active');
                landingPage.classList.add('hidden'); // Oculta o Landing Page da árvore DOM

                // Mostra a Interface interna do App (Feed, Menus, Sidebar)
                if (mainAppWrapper) {
                    mainAppWrapper.classList.remove('hidden');
                    // Aguarda 50ms para a animação iniciar suavemente
                    setTimeout(() => {
                        mainAppWrapper.style.animation = 'fadeIn 0.6s ease-out forwards';

                        // Se a pessoa entrou e a tela ativa já for o "mapa", inicia o mapa
                        const activeNav = document.querySelector('.nav-item.active');
                        if (activeNav && activeNav.dataset.view === 'map') {
                            initMap();
                        }
                    }, 50);
                }
            }, 500); // Tempo para o "fade-out" do landing page terminar
        }, 800); // 800ms fingindo que está carregando do banco de dados
    };

    // Submissão do form de Login
    if (loginForm) {
        loginForm.addEventListener('submit', (e) => {
            e.preventDefault(); // Evita recarrgar a página (o comportamento padrão do form HTML)
            mockAuthAndEnterApp(loginForm, 'Entrando...');
        });
    }

    // Submissão do form de Cadastro
    if (registerForm) {
        registerForm.addEventListener('submit', (e) => {
            e.preventDefault(); // Evita recarrgar a página
            mockAuthAndEnterApp(registerForm, 'Criando Conta...');
        });
    }

    // ==========================================
    // 0.2 ROLAGEM SUAVE (Smooth Scrolling) PARA A LANDING PAGE
    // ==========================================
    document.querySelectorAll('.landing-nav-links a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('href'); // Ex: "#recursos"
            const targetElement = document.querySelector(targetId);

            if (targetElement) {
                // Calcula a posição do elemento na tela para rolar até ele
                const topPos = targetElement.getBoundingClientRect().top + window.scrollY;

                window.scrollTo({
                    top: topPos - 80, // Subtrai 80px pra compensar a barra do menu lá em cima!
                    behavior: 'smooth' // Animação de rolagem lenta
                });
            }
        });
    });

    // ==========================================
    // 0.5 SISTEMA DE TROCA DE TEMA (CLARO / ESCURO)
    // ==========================================
    const themeToggleBtn = document.getElementById('theme-toggle');
    if (themeToggleBtn) {
        const themeIcon = themeToggleBtn.querySelector('i');
        const themeText = themeToggleBtn.querySelector('span');
        const body = document.body;

        // Procura no "LocalStorage" do Navegador se o usuário já escolheu Tema Claro antes
        const currentTheme = localStorage.getItem('rolezin-theme') || 'dark-theme';
        if (currentTheme === 'light-theme') {
            body.classList.replace('dark-theme', 'light-theme'); // Troca a classe do <body> do HTML
            themeIcon.classList.replace('ph-sun', 'ph-moon'); // Troca o Sol pela Lua
            themeText.textContent = 'Modo Escuro';
        }

        // Quando clicar no Botão de Tema...
        themeToggleBtn.addEventListener('click', (e) => {
            e.preventDefault();

            // Se for Claro, Vira Escuro
            if (body.classList.contains('light-theme')) {
                body.classList.replace('light-theme', 'dark-theme');
                localStorage.setItem('rolezin-theme', 'dark-theme'); // Salva preferência
                themeIcon.classList.replace('ph-moon', 'ph-sun');
                themeText.textContent = 'Modo Claro';
            }
            // Se for Escuro, Vira Claro
            else {
                body.classList.replace('dark-theme', 'light-theme');
                localStorage.setItem('rolezin-theme', 'light-theme'); // Salva preferência
                themeIcon.classList.replace('ph-sun', 'ph-moon');
                themeText.textContent = 'Modo Escuro';
            }
        });
    }

    // ==========================================
    // 1. NAVEGAÇÃO INTERNA & TROCA DE TELAS (O "ROTEADOR" DO SITE)
    // ==========================================
    // Todos os links do menu lateral tem um atributo `data-view="nome-da-tela"`
    const navItems = document.querySelectorAll('[data-view]');
    // Todas as "Telas" dentro do App tem a classe 'view-section' (Ex: feed, mapa, conqutas)
    const viewSections = document.querySelectorAll('.view-section');

    const filterBtns = document.querySelectorAll('.filter-btn'); // Botões de 'Lugares' / 'Eventos'

    let map = null; // Variável global pro mapa inicializar depois (LeafletJS)

    // Lógica principal do Menu
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();

            // 1. Remove a cor alaranjada 'active' de TODOS os botões do menu
            navItems.forEach(nav => nav.classList.remove('active'));
            // 2. Coloca a cor alaranjada (active) APENAS no botão que acabamos de clicar
            item.classList.add('active');

            // 3. Descobre o ID da tela baseado no dataset (ex: [data-view="map"] -> "#view-map")
            const targetViewId = `view-${item.dataset.view}`;
            const targetView = document.getElementById(targetViewId);

            // 4. Esconde TODAS as outras telas, ocultando a opacidade e adicionando 'hidden'
            viewSections.forEach(section => {
                if (section.id !== targetViewId) {
                    section.classList.remove('active');
                    setTimeout(() => {
                        if (!section.classList.contains('active')) {
                            section.classList.add('hidden'); // Display: none
                        }
                    }, 300); // 300ms = Duração da Animação do CSS
                }
            });

            // 5. Lógica de Expansão (Largura Total)
            // Se formos para o Mapa, Roteiros, Salvos ou Conquistas, o painel da direita some!
            const appContainer = document.querySelector('.app-container');
            const fullWidthViews = ['map', 'itineraries', 'saved', 'badges'];

            if (fullWidthViews.includes(item.dataset.view)) {
                appContainer?.classList.add('layout-2-cols'); // Transforma o Grid em apenas 2 colunas
            } else {
                appContainer?.classList.remove('layout-2-cols'); // Volta para as 3 colunas padrão
            }

            // 6. Mostra a Tela que queremos
            if (targetView) {
                targetView.classList.remove('hidden'); // Tira o display: none
                // Pequeno "truque" (10ms) para forçar o navegador a desenhar o HTML 
                // antes da classe 'active' animar a opacidade de 0 pra 1
                setTimeout(() => targetView.classList.add('active'), 10);

                // IMPORTANTE: Se a tela escolhida for o Mapa, manda Iniciar/Redesenhar a lib do Leaflet!
                if (item.dataset.view === 'map') {
                    initMap();
                }
            }
        });
    });

    // ==========================================
    // ANIMAÇÃO DE FILTROS DO FEED (Pílulas Superiores)
    // ==========================================
    filterBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            // Remove a classe Ativa (Branca) de todos os botões
            filterBtns.forEach(b => b.classList.remove('active'));
            btn.classList.add('active'); // Destaca apenas o clicado

            // Efeito visual de loading (Faz o feed ficar translúcido por 300ms)
            // Na prática, aqui você faria o C# buscar novos dados!
            const feedContainer = document.querySelector('.feed-container');
            feedContainer.style.opacity = '0.5';
            setTimeout(() => {
                feedContainer.style.opacity = '1';
            }, 300);
        });
    });

    // ==========================================
    // 2. INICIALIZAÇÃO DO MAPA (Usando Biblioteca "Leaflet JS")
    // O Leaflet é uma biblioteca aberta (tipo Google Maps, mas gratuita).
    // ==========================================
    function initMap() {
        const mapContainer = document.getElementById('map-container');
        if (!mapContainer) return; // Se não tem a div na tela, cancela.

        // Só inicializa se a variável 'map' ainda estiver vazia
        if (!map) {
            // L.map() cria a instância apontando pro ID 'map-container'
            // O SetView define a LATITUDE, LONGITUDE e o Nível de ZOOM (13 padrão)
            map = L.map('map-container').setView([-23.5505, -46.6333], 13); // Centro: São Paulo

            // Adiciona a imagem visual (TileLayer) do mapa!
            // Aqui estamos usando o CARTO 'Dark Matter' para combinar com o Dark Mode do Rolezin
            L.tileLayer('https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}{r}.png', {
                attribution: '&copy; OpenStreetMap & CARTO',
                subdomains: 'abcd',
                maxZoom: 20 // O quanto o usuário consegue dar zoom in
            }).addTo(map);

            // ================== PINS MOCKADOS (Exemplos) ==================
            // Em vez do banco de dados real, colocamos coordenadas de teste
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

            // Para cada Local no array de Teste...
            mockLocations.forEach(loc => {
                // Se for "Lugar Fixo", pinta de Amarelo. Se for "Evento", pinta de Rosa Choque
                const color = loc.type === 'places' ? '#ffb703' : '#f15bb5';

                // Usamos "L.divIcon" para criar Pins no mapa com HTML puro, usando CSS e Emoji
                const customIcon = L.divIcon({
                    className: 'custom-map-marker',
                    html: `<div style="background-color: ${color}; width: 30px; height: 30px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 16px; box-shadow: 0 0 10px ${color}; border: 2px solid white;">${loc.emoji}</div>`,
                    iconSize: [30, 30],
                    iconAnchor: [15, 15] // Ajusta para a ponta apontar para a coordenada real
                });

                // L.marker() injeta a coordenada no mapa. .bindPopup() cria a caixa de texto clicável!
                L.marker([loc.lat, loc.lng], { icon: customIcon })
                    .addTo(map)
                    .bindPopup(`<b>${loc.name}</b><br>${loc.title}`);
            });
        } else {
            // SE O MAPA JÁ EXISTIA...
            // "invalidateSize" é um comando crítico. Como mudamos CSS e o tamanho da tela muda,
            // precisamos pedir ao mapa para "recalcular" as dimensões de forma responsiva.
            setTimeout(() => {
                // Aguarda 400ms para a animação do CSS Grid acabar!
                map.invalidateSize();
            }, 400);
        }
    }

    // ==========================================
    // 3. RENDERIZAÇÃO DO FEED (Falso / Mockado)
    // Aqui nós criamos postagens falsas via Javascript só pro layout não ficar vazio.
    // ==========================================
    renderMockFeed();

    function renderMockFeed() {
        const feedContainer = document.querySelector('.feed-container');
        if (!feedContainer) return; // Se não estiver na tela que tem feed (ex: Landing Page), cancela.

        // Uma lista (Array) de Objetos simulando o que viria do Banco de Dados
        const mockPosts = [
            {
                id: 1,
                author: { name: "Camila Moura", handle: "camilam", avatar: "https://ui-avatars.com/api/?name=Camila+Moura&background=random" },
                type: "places", // Define a cor da Tag (Amarelo)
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
                type: "events", // Define a cor da tag (Rosa Choque)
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

        feedContainer.innerHTML = ''; // Limpa o aviso de "Carregando" que estava no HTML

        // Para cada Post na lista, criamos o HTML dele de forma dinâmica
        mockPosts.forEach(post => {
            // Decide a classe de cor ('bg-places' = amarelo, 'bg-events' = rosa)
            const typeClass = post.type === 'places' ? 'bg-places' : 'bg-events';

            // Cria a tag roxa de "Rolê PRO" se ela existir no dado
            const specialTagHtml = post.specialTag ? `<span class="post-special-tag">${post.specialTag}</span>` : '';

            // Mapeia todas as hashtags para spans em HTML e junta tudo (join) numa string só
            const tagsHtml = post.tags.map(tag => `<span class="post-hash">${tag}</span>`).join('');

            // Mapeia todas as fotos para a tag <img>
            const imagesHtml = post.images.map(img => `<img src="${img}" alt="Fotos do local" class="post-image">`).join('');

            // Constrói o HTML grandão do Card (O template literal ` ` permite colocar variáveis no meio)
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

            // Adiciona (+=) o código criado dentro do contêiner do Feed na tela!
            feedContainer.innerHTML += postHtml;
        });
    }

    // ==========================================
    // 4. LÓGICA DAS ABAS DO PERFIL (Postagens / Roteiros / Comentários)
    // ==========================================
    const profileTabs = document.querySelectorAll('.profile-tab');
    const tabContents = document.querySelectorAll('.tab-content');

    if (profileTabs.length > 0) {
        profileTabs.forEach(tab => {
            tab.addEventListener('click', () => {
                // 1. Tira a cor de 'ativo' de todas as abas acima
                profileTabs.forEach(t => t.classList.remove('active'));

                // 2. Acende a cor apenas na aba que foi clicada
                tab.classList.add('active');

                // 3. Oculta todos os conteúdos das abas em baixo
                tabContents.forEach(content => {
                    content.classList.remove('active');
                    content.classList.add('hidden'); // hidden faz display: none
                });

                // 4. Pega o "data-tab" (ex: "roteiros") para saber qual View mostrar ("#tab-roteiros")
                const targetId = `tab-${tab.dataset.tab}`;
                const targetContent = document.getElementById(targetId);

                if (targetContent) {
                    targetContent.classList.remove('hidden'); // Volta o display a funcionar
                    setTimeout(() => targetContent.classList.add('active'), 10); // Cria o Efeito de "Fade In" da opacidade
                }
            });
        });
    }

    // ==========================================
    // 5. LÓGICA DO FORMULÁRIO DE "CRIAR NOVO ROLÊ"
    // Permite adicionar dinamicamente várias "Paradas" dentro do mesmo rolê (vários lugares)
    // ==========================================
    const btnAddRoleItem = document.getElementById('btn-add-role-item');
    const roleItemsContainer = document.getElementById('role-items-container');
    let roleItemCount = 0; // Quantas paradas a pessoa já adicionou

    if (btnAddRoleItem && roleItemsContainer) {

        // Quando a pessoa acessar a tela de "Novo Rolê", criamos a primeira parada logo de cara,
        // para que ela não veja um formulário completamente vazio.
        const newPostNavBtn = document.querySelector('[data-view="newpost"]');
        if (newPostNavBtn) {
            newPostNavBtn.addEventListener('click', () => {
                if (roleItemCount === 0) {
                    addRoleItemForm();
                }
            });
        }

        // Se clicar em "Adicionar Parada", roda a função para criar mais um cardHTML
        btnAddRoleItem.addEventListener('click', () => {
            addRoleItemForm();
        });
    }

    // Função que INJETA HTMl (Constrói o formulário filho na tela)
    function addRoleItemForm() {
        roleItemCount++; // Soma 1 no contador
        const itemId = `role-item-${roleItemCount}`; // Ex: "role-item-3"

        // Desenhamos no Javascript exatamente a mesma estrutura HTML que precisaria
        // Cria botões únicos (com o id daquele bloco) para coisas como as Estrelas de Rating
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
                            <!-- O ID do Rating precisa ser único por formulário, pra não bugar as marcações das outras paradas -->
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
                            <select class="form-input" style="appearance: auto;">
                                <option value="1">Vazio e tranquilo</option>
                                <option value="2">Movimentado (Ideal)</option>
                                <option value="3">Lotado (Fila)</option>
                            </select>
                        </div>
                    </div>

                    <!-- Placeholder Visual pra área de Enviar Fotos -->
                    <div class="upload-zone" style="margin-top: 10px;">
                        <i class="ph ph-image"></i>
                        <p>Arraste fotos ou clique para adicionar mídia (Midia)</p>
                    </div>
                </div>
            </div>
        `;

        // insertAdjacentHTML adiciona o texto do código HTML direto pra dentro do "Container" sem apagar o que já tem
        roleItemsContainer.insertAdjacentHTML('beforeend', roleItemHtml);
    }

    // ==========================================
    // CANCELAR / PUBLICAR ROLÊ (Mock Simulator)
    // ==========================================
    const btnCancel = document.querySelector('.form-cancel');
    const btnSubmit = document.querySelector('.form-submit');

    // Se clicar em Cancelar
    if (btnCancel) {
        btnCancel.addEventListener('click', () => {
            // Em vez de salvar algo, a gente só clica (escondido) no botão do Feed para sair do Modal
            document.querySelector('[data-view="feed"]').click();
        });
    }

    // Se clicar em 'Publicar Rolê'
    if (btnSubmit) {
        btnSubmit.addEventListener('click', () => {
            // Finge que tá processando
            btnSubmit.innerHTML = '<i class="ph ph-spinner ph-spin"></i> Publicando...';

            // Depois de 1 segundo (1000ms) finge que deu certo!
            setTimeout(() => {
                alert('Rolê publicado com sucesso na base de dados (Mock)!');
                btnSubmit.innerHTML = 'Publicar Rolê 🚀';

                // Limpa os campos para o próximo post que a pessoa tentar fazer
                document.getElementById('post-title').value = '';
                document.getElementById('post-desc').value = '';
                roleItemsContainer.innerHTML = ''; // Joga fora todas as <Paradas> adicionadas via JS
                roleItemCount = 0; // Volta para zero

                // Manda de volta pro Feed
                document.querySelector('[data-view="feed"]').click();
            }, 1000);
        });
    }
});
