// AuthController  ->  POST /api/auth/connexion (jeton JWT)
import { post } from './api';

/** Renvoie { jeton, client }. 401 IdentifiantsInvalides si le courriel ou le mot de passe est incorrect. */
export const connecter = (courriel, motDePasse) => post('/api/auth/connexion', { courriel, motDePasse });

/** Le jeton est sans état : la déconnexion l'oublie simplement côté client. */
export const deconnecter = () => Promise.resolve(null);
