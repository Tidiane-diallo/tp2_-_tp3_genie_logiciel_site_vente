// ClientsController  ->  POST /api/clients, GET/PUT /api/clients/moi, /api/clients/moi/adresses
import { get, post, put, del } from './api';

/** InscriptionDto : { nom, courriel, motDePasse, telephone, adresse: AdresseSaisieDto }. 409 CourrielDejaUtilise. */
export const inscrire = (inscriptionDto) => post('/api/clients', inscriptionDto);

export const getProfil = () => get('/api/clients/moi');
/** ModifierProfilDto : { nom, telephone }. */
export const modifierProfil = (dto) => put('/api/clients/moi', dto);

export const getAdresses = () => get('/api/clients/moi/adresses');
/** AdresseSaisieDto : { libelle, rue, ville, province, codePostal, pays }. */
export const ajouterAdresse = (dto) => post('/api/clients/moi/adresses', dto);
export const modifierAdresse = (id, dto) => put(`/api/clients/moi/adresses/${id}`, dto);
export const supprimerAdresse = (id) => del(`/api/clients/moi/adresses/${id}`);
export const definirAdressePrincipale = (id) => put(`/api/clients/moi/adresses/${id}/principale`);
