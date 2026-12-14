import { CHAVE_TOKEN, obterUrlBaseApi } from './configuracao.js';

function criarCabecalhos(comCorpo) {
    const cabecalhos = {};
    const token = sessionStorage.getItem(CHAVE_TOKEN);

    if (comCorpo) {
        cabecalhos['Content-Type'] = 'application/json';
    }

    if (token) {
        cabecalhos.Authorization = `Bearer ${token}`;
    }

    return cabecalhos;
}

async function extrairMensagemDeErro(resposta) {
    const corpo = await resposta.json().catch(() => null);
    return corpo?.detail || corpo?.title || corpo?.message || `Erro HTTP: ${resposta.status}`;
}

async function processarResposta(resposta) {
    if (!resposta.ok) {
        const mensagem = await extrairMensagemDeErro(resposta);
        throw new Error(mensagem);
    }

    if (resposta.status === 204) {
        return null;
    }

    return resposta.json();
}

export async function requisitarApi(caminho, opcoes = {}) {
    const metodo = opcoes.metodo || 'GET';
    const possuiCorpo = opcoes.corpo !== undefined;
    const configuracao = {
        method: metodo,
        headers: criarCabecalhos(possuiCorpo)
    };

    if (possuiCorpo) {
        configuracao.body = JSON.stringify(opcoes.corpo);
    }

    const resposta = await fetch(`${obterUrlBaseApi()}${caminho}`, configuracao);
    return processarResposta(resposta);
}
