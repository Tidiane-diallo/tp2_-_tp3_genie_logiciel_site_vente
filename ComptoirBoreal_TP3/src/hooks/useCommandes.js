// ViewModel « Commandes »
import useChargement from './useChargement';
import * as commandeService from '../services/commandeService';

export const useModesLivraison = () => useChargement(() => commandeService.getModesLivraison(), []);
// Tant qu'aucune adresse n'est choisie, le récapitulatif reste « en chargement ».
export const useRecapitulatif = (mode, adresseId) =>
  useChargement(
    () => (adresseId ? commandeService.getRecapitulatif(mode, adresseId) : new Promise(() => {})),
    [mode, adresseId],
  );
export const useCommandesEnCours = () => useChargement(() => commandeService.getCommandesEnCours(), []);
export const useHistorique = () => useChargement(() => commandeService.getHistorique(), []);
export const useCommande = (numero) => useChargement(() => commandeService.getCommande(numero), [numero]);
