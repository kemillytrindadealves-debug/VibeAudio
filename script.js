    // Variáveis de Controle de Estado Local
        let curtido = false;
        let seguindo = false;
        let usuarioLogado = null;

        // Função de Login Simulado para demonstração de Perfis
        function simularLogin() {
            usuarioLogado = { nome: "SeuNome_Musica", avatar: "👤" };
            document.getElementById('userProfile').innerHTML = `
                <span class="perfil-ativo">🟢 ${usuarioLogado.nome}</span>
            `;
            alert("Você fez login como " + usuarioLogado.nome + "! Agora suas interações serão salvas com seu perfil.");
        }

        // Sistema Dinâmico de Curtir e Seguir
        function computarAcao(tipo) {
            if(tipo === 'curtir') {
                curtido = !curtido;
                const numSpan = document.getElementById('numCurtidas');
                let atual = parseInt(numSpan.innerText);
                numSpan.innerText = curtido ? atual + 1 : atual - 1;
                document.getElementById('btnCurtir').classList.toggle('ativo', curtido);
                document.getElementById('txtCurtir').innerText = curtido ? "Curtido!" : "Curtir";
            } else if(tipo === 'seguir') {
                seguindo = !seguindo;
                document.getElementById('btnSeguir').classList.toggle('ativo', seguindo);
                document.getElementById('txtSeguir').innerText = seguindo ? "Seguindo Gênero" : "Seguir Gênero";
            }
        }

        // Sistema de Cópia de Link Avançado
        function copiarLink() {
            navigator.clipboard.writeText(window.location.href);
            const txt = document.getElementById('txtCopiar');
            txt.innerText = "Link Copiado! ❌";
            setTimeout(() => { txt.innerText = "Copiar Link"; }, 2000);
        }

        // Sistema de Votação de Enquetes
        function votar(opcao) {
            const spanVoto = document.getElementById('voto' + opcao);
            let totalVotos = parseInt(spanVoto.innerText);
            spanVoto.innerText = totalVotos + 1;
            alert("Obrigado pelo seu voto! Sua opinião foi registrada.");
        }

        // Criação de novos comentários em tempo real na tela
        function adicionarComentario() {
            const texto = document.getElementById('novoComentario').value;
            if(!texto.trim()) return alert("Escreva algo antes de enviar!");

            const autor = usuarioLogado ? usuarioLogado.nome : "Visitante_Anonimo";
            const area = document.getElementById('areaComentarios');

            const novoCard = document.createElement('div');
            novoCard.className = "comentario-card novo-comentario";
            novoCard.innerHTML = `
                <div class="comentario-header">
                    <strong>${autor}</strong>
                    <span class="data-post">Agora mesmo</span>
                </div>
                <p class="comentario-corpo">${texto}</p>
                <div class="comentario-footer">
                    <button class="btn-sub-acao" onclick="votarComentario(this)">▲ Concordar (0)</button>
                    <button class="btn-sub-acao" onclick="votarComentario(this)">▼ Discordar (0)</button>
                </div>
            `;

            area.insertBefore(novoCard, area.firstChild);
            document.getElementById('novoComentario').value = ""; // Limpa a caixa
            
            // Atualiza contador
            let total = document.getElementById('totalComentarios');
            total.innerText = parseInt(total.innerText) + 1;
        }

        function votarComentario(botao) {
            botao.classList.toggle('ativo');
        }
    </script>