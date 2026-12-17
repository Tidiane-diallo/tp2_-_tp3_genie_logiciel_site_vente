// P3 — Consulter et modifier son profil
import { useState } from 'react';
import Champ from '../components/Champ';
import Alerte from '../components/Alerte';
import Chargement from '../components/Chargement';
import EspaceCompte from '../components/NavCompte';
import useTitre from '../hooks/useTitre';
import { Link } from 'react-router-dom';
import BlocAdresse from '../components/BlocAdresse';
import { useProfil, useAdresses } from '../hooks/useClient';
import * as clientService from '../services/clientService';
import { useSession } from '../contexte/SessionContexte';

export default function Profil() {
  const profil = useProfil();
  const adresses = useAdresses();
  const [enregistre, setEnregistre] = useState(false);
  const [erreur, setErreur] = useState(null);
  const { mettreAJourClient } = useSession();
  useTitre('Mon profil');

  const soumettre = async (e) => {
    e.preventDefault();
    setErreur(null);
    try {
      const client = await clientService.modifierProfil({
        nom: e.target.elements.nom.value.trim(),
        telephone: e.target.elements.telephone.value.trim(),
      });
      mettreAJourClient(client);
      setEnregistre(true);
    } catch (err) { setErreur(err); }
  };

  return (
    <EspaceCompte titre="Mon profil" intro="Ces informations servent à vous identifier et à vous joindre au sujet de vos commandes.">
      <Chargement etat={profil}>
        {(client) => (
          <form className="carte" onSubmit={soumettre} onChange={() => setEnregistre(false)}>
            <h2>Coordonnées</h2>
            {enregistre && <Alerte type="succes">Modifications enregistrées.</Alerte>}
            {erreur && <Alerte type="erreur" titre="Modifications non enregistrées">{erreur.message}</Alerte>}
            <div className="grille-form">
              <Champ id="nom" libelle="Nom complet" requis defaultValue={client.nom} className="large" />
              <Champ id="courriel" libelle="Adresse courriel" type="email" defaultValue={client.courriel}
                readOnly aide="Identifiant de votre compte (ne peut pas être modifié)." />
              <Champ id="telephone" libelle="Téléphone" type="tel" requis defaultValue={client.telephone} />
            </div>
            <div className="actions">
              <button type="reset" className="btn btn--tertiaire">Annuler les modifications</button>
              <button className="btn btn--primaire">Enregistrer les modifications</button>
            </div>
          </form>
        )}
      </Chargement>

      <section className="carte" aria-labelledby="titre-adresse-principale">
        <h2 id="titre-adresse-principale">Adresse de livraison principale</h2>
        <Chargement etat={adresses}>
          {(liste) => {
            const principale = liste.find((a) => a.estPrincipale);
            return (
              <div className="profil__adresse">
                {principale ? <BlocAdresse adresse={principale} /> : <p className="petit">Aucune adresse principale.</p>}
                <div>
                  <p className="petit">{liste.length} adresse{liste.length > 1 ? 's' : ''} enregistrée{liste.length > 1 ? 's' : ''}</p>
                  <Link to="/compte/adresses" className="btn btn--secondaire btn--petit">Gérer mes adresses</Link>
                </div>
              </div>
            );
          }}
        </Chargement>
      </section>
    </EspaceCompte>
  );
}
