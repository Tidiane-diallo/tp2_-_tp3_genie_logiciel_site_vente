// ProduitsController  ->  GET /api/produits?q=&categorie=, GET /api/produits/{id}, GET /api/categories
// La recherche et le filtrage sont faits par le serveur (spécification ProduitsRechercheSpecification).
import { get } from './api';

export const getCategories = () => get('/api/categories');

export const getProduits = ({ motCle = '', categorieId = null } = {}) => {
  const params = new URLSearchParams();
  if (motCle?.trim()) params.set('q', motCle.trim());
  if (categorieId) params.set('categorie', categorieId);
  const requete = params.toString();
  return get(`/api/produits${requete ? `?${requete}` : ''}`);
};

/** 404 ProduitIntrouvable. */
export const getProduit = (id) => get(`/api/produits/${encodeURIComponent(id)}`);
