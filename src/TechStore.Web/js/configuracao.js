const URL_PRODUCAO = 'https://app-techstore-api-f2f7fhhjbge6bvgn.canadacentral-01.azurewebsites.net';
const URL_LOCAL = 'http://localhost:5100';

export const CHAVE_TOKEN = 'techstore_token_jwt';
export const CHAVE_USUARIO = 'techstore_usuario_autenticado';
export const LIMITE_ESTOQUE_CRITICO = 10;
export const LIMITE_ESTOQUE_MEDIO = 50;

export function obterUrlBaseApi() {
    const ehAmbienteLocal =
        window.location.hostname === 'localhost' ||
        window.location.hostname === '127.0.0.1' ||
        window.location.protocol === 'file:';

    return ehAmbienteLocal ? URL_LOCAL : URL_PRODUCAO;
}
