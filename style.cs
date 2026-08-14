/* Configurações Gerais e Cores Modernas */
:root {
    --bg-principal: #121212;
    --bg-card: #1e1e1e;
    --bg-input: #2a2a2a;
    --cor-texto: #ffffff;
    --cor-suave: #b3b3b3;
    --cor-destaque: #1db954; /* Verde Musical */
    --cor-botao-hover: #292929;
}

body {
    background-color: var(--bg-principal);
    color: var(--cor-texto);
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    margin: 0;
    padding: 0;
}

/* Barra de Navegação */
.navbar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 20px 5%;
    background-color: #000000;
    border-bottom: 1px solid #282828;
}

.logo {
    font-size: 1.5rem;
    font-weight: bold;
    color: var(--cor-destaque);
}

.navbar nav a {
    color: var(--cor-suave);
    text-decoration: none;
    margin-right: 20px;
    transition: color 0.3s;
}

.navbar nav a:hover {
    color: var(--cor-texto);
}

.btn-login {
    background-color: var(--cor-destaque);
    color: black;
    border: none;
    padding: 8px 16px;
    border-radius: 20px;
    font-weight: bold;
    cursor: pointer;
}

/* Banner do Gênero */
.banner-genero {
    padding: 60px 5% 40px 5%;
    background: linear-gradient(180deg, #3a0000 0%, var(--bg-principal) 100%);
}

.banner-genero h1 {
    font-size: 3.5rem;
    margin: 0 0 10px 0;
}

.subtitulo {
    color: var(--cor-suave);
    font-size: 1.2rem;
    margin-bottom: 30px;
}

/* Botões de Ações Sociais */
.acoes-sociais {
    display: flex;
    gap: 15px;
}

.btn-acao {
    background-color: rgba(255, 255, 255, 0.1);
    color: white;
    border: 1px solid rgba(255, 255, 255, 0.2);
    padding: 10px 24px;
    border-radius: 30px;
    font-weight: 600;
    cursor: pointer;
    transition: all 0.2s;
}

.btn-acao:hover {
    background-color: rgba(255, 255, 255, 0.2);
    transform: scale(1.05);
}

.btn-acao.ativo {
    background-color: var(--cor-destaque);
    color: black;
    border-color: var(--cor-destaque);
}

/* Painel de Votos e Enquetes */
.painel-votos {
    background-color: var(--bg-card);
    margin: 20px 5%;
    padding: 25px;
    border-radius: 12px;
    border: 1px solid #282828;
}

.opcoes-voto {
    display: flex;
    flex-direction: column;
    gap: 10px;
    margin-top: 15px;
}

.btn-voto {
    background-color: var(--bg-input);
    color: white;
    border: 1px solid #3e3e3e;
    padding: 12px 20px;
    border-radius: 8px;
    text-align: left;
    cursor: pointer;
    transition: background 0.3s;
}

.btn-voto:hover {
    background-color: #3e3e3e;
}

/* Corpo do Artigo / Texto */
.artigo-texto {
    padding: 20px 5%;
    font-size: 1.1rem;
    line-height: 1.8;
    color: #e0e0e0;
}

.player-musica {
    margin: 40px 0;
    border-radius: 12px;
    overflow: hidden;
}

/* Seção de Comentários / Fórum */
.secao-comentarios {
    padding: 40px 5%;
    background-color: #181818;
    border-top: 1px solid #282828;
}

.caixa-criar-comentario textarea {
    width: 100%;
    height: 100px;
    background-color: var(--bg-input);
    color: white;
    border: 1px solid #3e3e3e;
    border-radius: 8px;
    padding: 15px;
    box-sizing: border-box;
    resize: vertical;
    font-family: inherit;
}

.btn-enviar {
    background-color: white;
    color: black;
    border: none;
    padding: 12px 24px;
    border-radius: 25px;
    font-weight: bold;
    margin-top: 10px;
    cursor: pointer;
    float: right;
}

.lista-comentarios {
    margin-top: 60px;
    clear: both;
}

/* Cards de Comentários e Debates */
.comentario-card {
    background-color: var(--bg-card);
    padding: 20px;
    border-radius: 8px;
    margin-bottom: 20px;
    border-left: 4px solid var(--cor-suave);
}

.comentario-header {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 10px;
    font-size: 0.9rem;
}

.user-badge {
    background-color: #ff3e3e;
    font-size: 0.75rem;
    padding: 2px 8px;
    border-radius: 4px;
    font-weight: bold;
}

.data-post {
    color: var(--cor-suave);
}

.comentario-footer {
    display: flex;
    gap: 15px;
    margin-top: 15px;
}

.btn-sub-acao {
    background: none;
    border: none;
    color: var(--cor-suave);
    cursor: pointer;
    font-size: 0.85rem;
}

.btn-sub-acao:hover, .btn-sub-acao.ativo {
    color: white;
}

/* Estilo para Respostas Aninhadas (Conversa em Árvore) */
.respostas-container {
    margin-left: 40px;
    margin-top: 15px;
    border-left: 2px dashed #3e3e3e;
    padding-left: 20px;
}

.comentario-card.resposta {
    background-color: rgba(255, 255, 255, 0.02);
    border-left: 4px solid var(--cor-destaque);
}

.perfil-ativo {
    font-weight: bold;
    color: var(--cor-destaque);
}