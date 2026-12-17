// CommandesController
//   GET  /api/livraison/modes
//   POST /api/commandes/verification-stock      (409 StockInsuffisant + liste des articles à corriger)
//   GET  /api/commandes/recapitulatif?mode=&adresseId=
//   GET  /api/commandes?statut=en-cours | ?statut=terminees
//   GET  /api/commandes/{numero}                 (404 CommandeIntrouvable)
//   POST /api/commandes/{numero}/choix-indisponibles   -> transmis au processus en XML
import { get, post } from './api';

export const getModesLivraison = () => get('/api/livraison/modes');

export const verifierStock = () => post('/api/commandes/verification-stock');

export const getRecapitulatif = (codeMode = 'Standard', adresseId) =>
  get(`/api/commandes/recapitulatif?mode=${encodeURIComponent(codeMode)}&adresseId=${encodeURIComponent(adresseId)}`);

export const getCommandesEnCours = () => get('/api/commandes?statut=en-cours');
export const getHistorique = () => get('/api/commandes?statut=terminees');
export const getCommande = (numero) => get(`/api/commandes/${encodeURIComponent(numero)}`);

/** choix : 'LivraisonPartielle' | 'AnnulationComplete'. Renvoie le CommandeDetailDto à jour. */
export const transmettreChoixIndisponibles = (numero, choix) =>
  post(`/api/commandes/${encodeURIComponent(numero)}/choix-indisponibles`, { choix });
