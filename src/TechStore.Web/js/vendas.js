import { requisitarApi } from './clienteApi.js';
import { escaparHtml, exibirNotificacao, formatarMoeda } from './interfaceUsuario.js';

const NOMES_DESCONTO = {
    0: 'Sem desconto',
    1: 'Por categoria',
    2: 'Por cupom'
};

let aoRegistrarVenda = async () => {};

function obterElemento(id) {
    return document.getElementById(id);
}

function alternarCampoCupom() {
    const tipo = Number(obterElemento('venda-tipo-desconto').value);
    const grupoCupom = obterElemento('grupo-cupom');
    grupoCupom.style.display = tipo === 2 ? 'flex' : 'none';
}

function lerDadosDaVenda() {
    return {
        produtoId: Number(obterElemento('venda-produto').value),
        quantidade: Number(obterElemento('venda-quantidade').value),
        tipoDeDesconto: Number(obterElemento('venda-tipo-desconto').value),
        codigoCupom: obterElemento('venda-cupom').value.trim() || null
    };
}

function criarItemVenda(venda) {
    const descontoTexto = NOMES_DESCONTO[venda.tipoDeDesconto] || 'Padrão';
    const data = new Date(venda.dataVenda).toLocaleString('pt-BR');

    return `
        <div class="feed-item">
            <div>
                <strong>${escaparHtml(venda.nomeProduto)}</strong>
                <div class="feed-meta">${venda.quantidade} un. • ${descontoTexto} • ${data}</div>
            </div>
            <div class="price-cell">${formatarMoeda(venda.valorFinal)}</div>
        </div>
    `;
}

export function atualizarOpcoesDeProdutos(produtos) {
    const seletor = obterElemento('venda-produto');
    const opcoes = produtos.map(
        produto => `<option value="${produto.id}">${escaparHtml(produto.nome)} (Estoque: ${produto.quantidadeEstoque})</option>`
    );

    seletor.innerHTML = `<option value="">Selecione um produto...</option>${opcoes.join('')}`;
}

export async function carregarVendas() {
    const lista = obterElemento('lista-vendas');

    try {
        const vendas = await requisitarApi('/api/vendas');

        if (vendas.length === 0) {
            lista.innerHTML = '<p class="feed-vazio">Nenhuma venda registrada até o momento.</p>';
            return;
        }

        lista.innerHTML = vendas.slice(0, 6).map(criarItemVenda).join('');
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}

async function enviarVenda(evento) {
    evento.preventDefault();
    const dados = lerDadosDaVenda();

    try {
        const venda = await requisitarApi('/api/vendas', { metodo: 'POST', corpo: dados });
        obterElemento('formVenda').reset();
        alternarCampoCupom();
        exibirNotificacao(`Venda registrada! Valor final: ${formatarMoeda(venda.valorFinal)}`, 'success');
        await aoRegistrarVenda();
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}

export function inicializarVendas(callbackPosVenda) {
    aoRegistrarVenda = callbackPosVenda;
    obterElemento('venda-tipo-desconto').addEventListener('change', alternarCampoCupom);
    obterElemento('formVenda').addEventListener('submit', enviarVenda);
    alternarCampoCupom();
}
