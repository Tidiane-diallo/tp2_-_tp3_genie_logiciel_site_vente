/**
 * Client HTTP REST/JSON : seul point d'accès réseau du client Web (patron MVVM, couche « service client »).
 * Les services traduisent chaque opération en un appel vers ComptoirBoreal.WebAPI.
 * Les erreurs arrivent en application/problem+json avec un « code » stable
 * (CourrielDejaUtilise, IdentifiantsInvalides, StockInsuffisant, PaiementRefuse, CommandeIntrouvable…).
 */
const BASE = (import.meta.env.VITE_API_URL ?? 'https://localhost:5001').replace(/\/$/, '');

export class ApiErreur extends Error {
  constructor(code, message, details = null, statut = 0) {
    super(message);
    this.code = code;       // ex. 'PaiementRefuse' (HTTP 402)
    this.details = details; // ex. produits en stock insuffisant (HTTP 409)
    this.statut = statut;
  }
}

const MESSAGES = {
  400: 'Certaines informations sont invalides.',
  401: 'Votre session a expiré. Reconnectez-vous.',
  403: 'Accès refusé.',
  404: 'Ressource introuvable.',
  409: 'Conflit : rechargez la page et réessayez.',
  503: 'Un service externe est momentanément indisponible.',
};

// Messages techniques produits par ASP.NET Core (liaison de modèle, JSON) : jamais affichés tels quels.
const MESSAGE_TECHNIQUE = /^(The |A value|A non-empty|'.*' is not|The JSON value|Unexpected|One or more)/i;

/** Message en français pour une réponse d'erreur (les erreurs de validation brutes du serveur sont traduites). */
export const messageErreur = (json, statut) => {
  const detail = json?.detail;
  if (detail && !MESSAGE_TECHNIQUE.test(detail)) return detail;
  if (statut === 400) {
    const champs = Object.keys(json?.details ?? json?.errors ?? {}).join(' ').toLowerCase();
    if (champs.includes('mode')) return 'Mode de livraison invalide.';
    if (champs.includes('adresse')) return 'Adresse de livraison invalide.';
  }
  return MESSAGES[statut] ?? 'Une erreur inattendue est survenue.';
};

// La session (SessionContexte) fournit le jeton et la réaction à un jeton expiré.
let lireJeton = () => null;
let surNonAutorise = () => {};
export const configurerApi = ({ jeton, nonAutorise }) => {
  lireJeton = jeton;
  surNonAutorise = nonAutorise;
};

export async function appeler(methode, chemin, corps) {
  const jeton = lireJeton();
  let reponse;
  try {
    reponse = await fetch(BASE + chemin, {
      method: methode,
      headers: {
        Accept: 'application/json',
        ...(corps !== undefined ? { 'Content-Type': 'application/json' } : {}),
        ...(jeton ? { Authorization: `Bearer ${jeton}` } : {}),
      },
      body: corps !== undefined ? JSON.stringify(corps) : undefined,
    });
  } catch {
    throw new ApiErreur('ServeurInjoignable',
      'Le serveur ne répond pas. Vérifiez que l’API Comptoir Boréal est démarrée.');
  }

  const texte = await reponse.text();
  let json = null;
  try { json = texte ? JSON.parse(texte) : null; } catch { /* réponse non JSON */ }

  if (!reponse.ok) {
    if (reponse.status === 401 && jeton) surNonAutorise();
    throw new ApiErreur(
      json?.code ?? `Http${reponse.status}`,
      messageErreur(json, reponse.status),
      json?.details ?? null,
      reponse.status,
    );
  }
  return json;
}

export const get = (chemin) => appeler('GET', chemin);
export const post = (chemin, corps = {}) => appeler('POST', chemin, corps);
export const put = (chemin, corps = {}) => appeler('PUT', chemin, corps);
export const del = (chemin) => appeler('DELETE', chemin);
