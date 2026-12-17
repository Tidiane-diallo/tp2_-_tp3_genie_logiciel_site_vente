// ViewModel « Panier » : état partagé fourni par PanierContexte (store React).
import { usePanierPartage } from '../contexte/PanierContexte';

export const usePanier = () => usePanierPartage();
