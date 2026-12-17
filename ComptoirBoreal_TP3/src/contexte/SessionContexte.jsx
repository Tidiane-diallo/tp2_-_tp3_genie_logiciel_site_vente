import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import * as authService from '../services/authService';
import { configurerApi } from '../services/api';

/**
 * ViewModel « Session » : jeton JWT renvoyé par AuthController + client connecté.
 * Le jeton est gardé dans sessionStorage (onglet courant) ; le stockage est protégé par try/catch.
 */
const SessionContexte = createContext(null);
const CLE = 'session-comptoir-boreal';

const lire = () => { try { return JSON.parse(sessionStorage.getItem(CLE)); } catch { return null; } };
const ecrire = (v) => {
  try {
    if (v) sessionStorage.setItem(CLE, JSON.stringify(v));
    else sessionStorage.removeItem(CLE);
  } catch { /* stockage indisponible : ignoré */ }
};

// Configuré dès le chargement du module : les effets des composants enfants (ex. chargement du panier)
// s'exécutent avant ceux de ce fournisseur. Un 401 sur une requête authentifiée ferme la session.
let oublierSession = () => ecrire(null);
configurerApi({ jeton: () => lire()?.jeton ?? null, nonAutorise: () => oublierSession() });

export function SessionFournisseur({ children }) {
  const [session, setSession] = useState(lire);

  const oublier = useCallback(() => { setSession(null); ecrire(null); }, []);
  useEffect(() => { oublierSession = oublier; }, [oublier]);

  const connecter = async (courriel, motDePasse) => {
    const resultat = await authService.connecter(courriel, motDePasse); // { jeton, client }
    ecrire(resultat); setSession(resultat);
    return resultat;
  };

  const deconnecter = async () => {
    await authService.deconnecter();
    oublier();
  };

  /** Après une modification du profil : garde l'en-tête à jour. */
  const mettreAJourClient = (client) => {
    const nouvelle = { ...lire(), client };
    ecrire(nouvelle); setSession(nouvelle);
  };

  return (
    <SessionContexte.Provider value={{
      estConnecte: !!session?.jeton, client: session?.client, connecter, deconnecter, mettreAJourClient,
    }}>
      {children}
    </SessionContexte.Provider>
  );
}

// eslint-disable-next-line react-refresh/only-export-components
export const useSession = () => useContext(SessionContexte);
