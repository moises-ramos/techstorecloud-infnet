import { CHAVE_TOKEN, CHAVE_USUARIO } from './configuracao.js';
import { requisitarApi } from './clienteApi.js';
import { exibirNotificacao } from './interfaceUsuario.js';
import { carregarProdutos, inicializarCatalogo } from './catalogo.js';
import { atualizarOpcoesDeProdutos, carregarVendas, inicializarVendas } from './vendas.js';
import { carregarAlertas } from './alertas.js';

function obterElemento(id) {
    return document.getElementById(id);
}

function alternarVisibilidadeAutenticada(autenticado) {
    obterElemento('secao-login').style.display = autenticado ? 'none' : 'block';
    obterElemento('painel-autenticado').style.display = autenticado ? 'block' : 'none';
    obterElemento('barra-usuario').style.display = autenticado ? 'flex' : 'none';
}

function atualizarCabecalhoUsuario() {
    const dadosTexto = sessionStorage.getItem(CHAVE_USUARIO);

    if (!dadosTexto) {
        return;
    }

    const dados = JSON.parse(dadosTexto);
    obterElemento('usuario-logado').textContent = `${dados.usuario} (${dados.perfil})`;
}

async function recarregarPainelCompleto() {
    await Promise.all([carregarProdutos(), carregarVendas(), carregarAlertas()]);
}

async function realizarLogin(evento) {
    evento.preventDefault();

    const credenciais = {
        usuario: obterElemento('login-usuario').value.trim(),
        senha: obterElemento('login-senha').value
    };

    try {
        const resposta = await requisitarApi('/api/autenticacao/login', { metodo: 'POST', corpo: credenciais });
        sessionStorage.setItem(CHAVE_TOKEN, resposta.token);
        sessionStorage.setItem(CHAVE_USUARIO, JSON.stringify({ usuario: resposta.usuario, perfil: resposta.perfil }));

        alternarVisibilidadeAutenticada(true);
        atualizarCabecalhoUsuario();
        exibirNotificacao('Login realizado com sucesso!', 'success');
        await recarregarPainelCompleto();
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}

function encerrarSessao() {
    sessionStorage.removeItem(CHAVE_TOKEN);
    sessionStorage.removeItem(CHAVE_USUARIO);
    alternarVisibilidadeAutenticada(false);
    exibirNotificacao('Sessão encerrada.', 'info');
}

document.addEventListener('DOMContentLoaded', async () => {
    inicializarCatalogo(atualizarOpcoesDeProdutos);
    inicializarVendas(recarregarPainelCompleto);

    obterElemento('formLogin').addEventListener('submit', realizarLogin);
    obterElemento('btn-sair').addEventListener('click', encerrarSessao);

    const autenticado = Boolean(sessionStorage.getItem(CHAVE_TOKEN));
    alternarVisibilidadeAutenticada(autenticado);

    if (!autenticado) {
        return;
    }

    atualizarCabecalhoUsuario();
    await recarregarPainelCompleto();
});
