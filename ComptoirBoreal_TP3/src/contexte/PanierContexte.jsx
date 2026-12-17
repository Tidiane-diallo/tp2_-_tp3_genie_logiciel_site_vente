import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { useSession } from './SessionContexte';
import * as panierService from '../services/panierService';

/**
 * ViewModel « Panier » partagé (store React) : un seul état pour l'en-tête (pastille),
 * la fiche produit et la page Panier. Les vues appellent ses actions ; il appelle le service
 * et remplace son état par le PanierDto renvoyé par le serveur. Aucun calcul de montant ici.
 */
const PanierContexte = createContext(null);
const VIDE = { lignes: [], nombreArticles: 0, sousTotal: 0, taxes: { tps: 0, tvq: 0, total: 0 }, totalAvantLivraison: 0 };

export function PanierFournisseur({ children }) {
  const { estConnecte } = useSession();
  const [etat, setEtat] = useState({ donnees: null, chargement: true, erreur: null });
  const [operation, setOperation] = useState({ enCours: false, erreur: null });

  const recharger = useCallback(async () => {
    if (!estConnecte) return; // état dérivé ci-dessous : panier vide tant qu'aucun client n'est connecté
    try {
      setEtat({ donnees: await panierService.getPanier(), chargement: false, erreur: null });
    } catch (erreur) {
      setEtat({ donnees: null, chargement: false, erreur });
    }
  }, [estConnecte]);

  useEffect(() => { recharger(); }, [recharger]);

  /** Exécute une action du panier ; l'erreur est exposée à la vue, puis relancée pour l'appelant. */
  const executer = async (appel) => {
    setOperation({ enCours: true, erreur: null });
    try {
      const panier = await appel();
      setEtat({ donnees: panier, chargement: false, erreur: null });
      setOperation({ enCours: false, erreur: null });
      return panier;
    } catch (erreur) {
      setOperation({ enCours: false, erreur });
      throw erreur;
    }
  };

  const actions = {
    recharger,
    ajouter: (produitId, quantite) => executer(() => panierService.ajouterProduit(produitId, quantite)),
    modifierQuantite: (produitId, quantite) => executer(() => panierService.modifierQuantite(produitId, quantite)),
    retirer: (produitId) => executer(() => panierService.retirerProduit(produitId)),
    vider: () => executer(() => panierService.viderPanier()),
    effacerErreur: () => setOperation((o) => ({ ...o, erreur: null })),
  };

  const valeur = estConnecte ? etat : { donnees: VIDE, chargement: false, erreur: null };
  return (
    <PanierContexte.Provider value={{ ...valeur, operation, ...actions }}>
      {children}
    </PanierContexte.Provider>
  );
}

// eslint-disable-next-line react-refresh/only-export-components
export const usePanierPartage = () => useContext(PanierContexte);
