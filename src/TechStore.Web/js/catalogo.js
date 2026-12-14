import { requisitarApi } from './clienteApi.js';
import {
    escaparHtml,
    exibirNotificacao,
    formatarMoeda,
    obterClasseDeEstoque
} from './interfaceUsuario.js';

const estado = {
    produtos: [],
    idEmExclusao: null,
    emEdicao: false
};

let aoAtualizarCatalogo = () => {};

function obterElemento(id) {
    return document.getElementById(id);
}

function lerDadosDoFormulario() {
    return {
        nome: obterElemento('nome').value.trim(),
        descricao: obterElemento('descricao').value.trim(),
        categoria: obterElemento('categoria').value,
        preco: parseFloat(obterElemento('preco').value),
        quantidadeEstoque: parseInt(obterElemento('estoque').value, 10)
    };
}

function criarLinhaProduto(produto) {
    const descricao = produto.descricao
        ? `<div class="product-desc" title="${escaparHtml(produto.descricao)}">${escaparHtml(produto.descricao)}</div>`
        : '';

    return `
        <tr>
            <td style="color: var(--text-muted); font-variant-numeric: tabular-nums;">#${produto.id}</td>
            <td>
                <div class="product-name">${escaparHtml(produto.nome)}</div>
                ${descricao}
            </td>
            <td><span class="category-badge">${escaparHtml(produto.categoria)}</span></td>
            <td class="price-cell">${formatarMoeda(produto.preco)}</td>
            <td class="${obterClasseDeEstoque(produto.quantidadeEstoque)} stock-cell">${produto.quantidadeEstoque}</td>
            <td>
                <div class="actions-cell">
                    <button class="btn-action btn-edit" data-acao="editar" data-id="${produto.id}" title="Editar produto">Editar</button>
                    <button class="btn-action btn-delete" data-acao="excluir" data-id="${produto.id}" title="Excluir produto">Excluir</button>
                </div>
            </td>
        </tr>
    `;
}

function renderizarTabela(lista) {
    const tabela = obterElemento('tabela-produtos');
    const conteinerTabela = obterElemento('tabela-produtos-container');
    const estadoVazio = obterElemento('empty-state');

    if (lista.length === 0) {
        tabela.innerHTML = '';
        conteinerTabela.style.display = 'none';
        estadoVazio.style.display = 'flex';
        return;
    }

    conteinerTabela.style.display = '';
    estadoVazio.style.display = 'none';
    tabela.innerHTML = lista.map(criarLinhaProduto).join('');
}

function atualizarEstatisticas(lista) {
    const categorias = new Set(lista.map(produto => produto.categoria));
    const valorTotal = lista.reduce((soma, produto) => soma + produto.preco * produto.quantidadeEstoque, 0);
    const totalEstoque = lista.reduce((soma, produto) => soma + produto.quantidadeEstoque, 0);

    obterElemento('stat-total').textContent = lista.length;
    obterElemento('stat-categories').textContent = categorias.size;
    obterElemento('stat-value').textContent = formatarMoeda(valorTotal);
    obterElemento('stat-stock').textContent = totalEstoque.toLocaleString('pt-BR');
}

function preencherFormularioParaEdicao(produto) {
    obterElemento('produto-id').value = produto.id;
    obterElemento('nome').value = produto.nome;
    obterElemento('descricao').value = produto.descricao || '';
    obterElemento('categoria').value = produto.categoria;
    obterElemento('preco').value = produto.preco;
    obterElemento('estoque').value = produto.quantidadeEstoque;
}

function alternarModoFormulario(emEdicao, titulo) {
    estado.emEdicao = emEdicao;
    obterElemento('form-title').textContent = titulo;
    obterElemento('btn-submit-text').textContent = emEdicao ? 'Atualizar Produto' : 'Cadastrar Produto';
    obterElemento('btn-submit').classList.toggle('btn-update', emEdicao);
    obterElemento('btn-cancel-edit').style.display = emEdicao ? 'block' : 'none';
}

export function cancelarEdicao() {
    obterElemento('produto-id').value = '';
    obterElemento('formProduto').reset();
    alternarModoFormulario(false, 'Cadastrar Produto');
}

function iniciarEdicao(id) {
    const produto = estado.produtos.find(item => item.id === id);

    if (!produto) {
        return;
    }

    preencherFormularioParaEdicao(produto);
    alternarModoFormulario(true, `Editar Produto #${id}`);
    obterElemento('form-section').scrollIntoView({ behavior: 'smooth', block: 'start' });
}

function abrirModalExclusao(id) {
    const produto = estado.produtos.find(item => item.id === id);

    if (!produto) {
        return;
    }

    estado.idEmExclusao = id;
    obterElemento('modal-message').textContent = `Tem certeza que deseja excluir o produto "${produto.nome}"?`;
    obterElemento('modal-overlay').classList.add('show');
}

export function fecharModalExclusao() {
    obterElemento('modal-overlay').classList.remove('show');
    estado.idEmExclusao = null;
}

async function confirmarExclusao() {
    if (!estado.idEmExclusao) {
        return;
    }

    try {
        await requisitarApi(`/api/produtos/${estado.idEmExclusao}`, { metodo: 'DELETE' });
        fecharModalExclusao();
        exibirNotificacao('Produto excluído com sucesso!', 'success');
        await carregarProdutos();
    } catch (erro) {
        fecharModalExclusao();
        exibirNotificacao(erro.message, 'error');
    }
}

async function salvarProduto(evento) {
    evento.preventDefault();
    const id = obterElemento('produto-id').value;
    const dados = lerDadosDoFormulario();

    try {
        const caminho = estado.emEdicao && id ? `/api/produtos/${id}` : '/api/produtos';
        const metodo = estado.emEdicao && id ? 'PUT' : 'POST';

        await requisitarApi(caminho, { metodo, corpo: dados });
        cancelarEdicao();
        exibirNotificacao(metodo === 'PUT' ? 'Produto atualizado com sucesso!' : 'Produto cadastrado com sucesso!', 'success');
        await carregarProdutos();
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}

function filtrarProdutos() {
    const termo = obterElemento('search-input').value.toLowerCase().trim();

    if (!termo) {
        renderizarTabela(estado.produtos);
        return;
    }

    const filtrados = estado.produtos.filter(produto =>
        produto.nome.toLowerCase().includes(termo) ||
        produto.categoria.toLowerCase().includes(termo) ||
        (produto.descricao || '').toLowerCase().includes(termo)
    );

    renderizarTabela(filtrados);
}

function tratarCliqueTabela(evento) {
    const botao = evento.target.closest('button[data-acao]');

    if (!botao) {
        return;
    }

    const id = Number(botao.dataset.id);
    const acao = botao.dataset.acao === 'editar' ? iniciarEdicao : abrirModalExclusao;
    acao(id);
}

export async function carregarProdutos() {
    try {
        estado.produtos = await requisitarApi('/api/produtos');
        renderizarTabela(estado.produtos);
        atualizarEstatisticas(estado.produtos);
        aoAtualizarCatalogo(estado.produtos);
    } catch (erro) {
        exibirNotificacao(erro.message, 'error');
    }
}

export function inicializarCatalogo(callbackAtualizacao) {
    aoAtualizarCatalogo = callbackAtualizacao;
    obterElemento('formProduto').addEventListener('submit', salvarProduto);
    obterElemento('btn-cancel-edit').addEventListener('click', cancelarEdicao);
    obterElemento('search-input').addEventListener('input', filtrarProdutos);
    obterElemento('tabela-produtos').addEventListener('click', tratarCliqueTabela);
    obterElemento('btn-confirm-delete').addEventListener('click', confirmarExclusao);
    obterElemento('btn-cancel-delete').addEventListener('click', fecharModalExclusao);
    obterElemento('modal-overlay').addEventListener('click', fecharModalExclusao);
}
