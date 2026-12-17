// PanierController  ->  GET /api/panier, POST/PUT/DELETE /api/panier/lignes, DELETE /api/panier
// Chaque opération renvoie le PanierDto à jour (montants calculés par le serveur).
import { get, post, put, del } from './api';

export const getPanier = () => get('/api/panier');
export const ajouterProduit = (produitId, quantite) => post('/api/panier/lignes', { produitId, quantite });
export const modifierQuantite = (produitId, quantite) => put(`/api/panier/lignes/${produitId}`, { quantite });
export const retirerProduit = (produitId) => del(`/api/panier/lignes/${produitId}`);
export const viderPanier = () => del('/api/panier');
