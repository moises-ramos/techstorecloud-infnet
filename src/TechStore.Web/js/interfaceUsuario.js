import { LIMITE_ESTOQUE_CRITICO, LIMITE_ESTOQUE_MEDIO } from './configuracao.js';

export function escaparHtml(texto) {
    const elemento = document.createElement('div');
    elemento.textContent = texto ?? '';
    return elemento.innerHTML;
}

export function formatarMoeda(valor) {
    return Number(valor).toLocaleString('pt-BR', {
        style: 'currency',
        currency: 'BRL'
    });
}

export function obterClasseDeEstoque(quantidade) {
    if (quantidade <= LIMITE_ESTOQUE_CRITICO) {
        return 'stock-low';
    }

    if (quantidade <= LIMITE_ESTOQUE_MEDIO) {
        return 'stock-medium';
    }

    return 'stock-high';
}

export function exibirNotificacao(mensagem, tipo = 'info') {
    const toast = document.getElementById('toast');
    toast.textContent = mensagem;
    toast.className = `toast toast-${tipo} show`;

    setTimeout(() => {
        toast.classList.remove('show');
    }, 4000);
}
