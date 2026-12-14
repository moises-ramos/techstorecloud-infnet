import { requisitarApi } from './clienteApi.js';
import { escaparHtml, exibirNotificacao } from './interfaceUsuario.js';

function criarItemAlerta(alerta) {
    const data = new Date(alerta.dataCriacao).toLocaleString('pt-BR');

    return `
        <div class="feed-item alerta-critico">
            <div>
                <strong>${escaparHtml(alerta.nomeProduto)}</strong>
                <div class="feed-meta">${escaparHtml(alerta.mensagem)} • ${data}</div>
            </div>
            <span class="badge-alerta">${alerta.quantidadeRestante} un.</span>
        </div>
    `;
}

export async function carregarAlertas() {
    const lista = document.getElementById('lista-alertas');

    try {
        const alertas = await requisitarApi('/api/alertas');

        if (alertas.length === 0) {
            lista.innerHTML = '<p class="feed-vazio">Nenhum alerta de estoque crítico disparado.</p>';
            return;
        }

        lista.innerHTML = alertas.slice(0, 6).map(criarItemAlerta).join('');
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}
