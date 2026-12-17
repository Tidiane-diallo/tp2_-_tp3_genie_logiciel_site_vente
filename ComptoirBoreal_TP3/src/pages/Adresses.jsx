// P4 — Gérer plusieurs adresses de livraison (ajouter, modifier, supprimer)
import { useState } from 'react';
import Chargement from '../components/Chargement';
import EspaceCompte from '../components/NavCompte';
import Icone from '../components/Icone';
import useTitre from '../hooks/useTitre';
import BlocAdresse from '../components/BlocAdresse';
import FormulaireAdresse, { lireAdresse } from '../components/FormulaireAdresse';
import Alerte from '../components/Alerte';
import { useAdresses } from '../hooks/useClient';
import * as clientService from '../services/clientService';

export default function Adresses() {
  const adresses = useAdresses();
  const [edition, setEdition] = useState(null); // null | 'nouvelle' | AdresseDto
  const [message, setMessage] = useState(null);
  const [aSupprimer, setASupprimer] = useState(null); // id de l'adresse dont on demande confirmation
  useTitre('Mes adresses');

  const [erreur, setErreur] = useState(null);

  /** Exécute une action, affiche son message, puis recharge la liste depuis le serveur. */
  const executer = async (action, succes) => {
    setErreur(null); setMessage(null);
    try {
      await action();
      setMessage(succes);
      adresses.recharger();
      return true;
    } catch (err) { setErreur(err); return false; }
  };

  const enregistrer = async (e) => {
    e.preventDefault();
    const dto = lireAdresse(e.target, 'edit');
    const principale = e.target.elements.principale.checked;
    const ok = await executer(async () => {
      const a = edition === 'nouvelle'
        ? await clientService.ajouterAdresse(dto)
        : await clientService.modifierAdresse(edition.id, dto);
      if (principale && !a.estPrincipale) await clientService.definirAdressePrincipale(a.id);
    }, edition === 'nouvelle' ? 'Adresse ajoutée.' : 'Adresse modifiée.');
    if (ok) setEdition(null);
  };

  const supprimer = async (a) => {
    setASupprimer(null);
    await executer(() => clientService.supprimerAdresse(a.id), `L’adresse « ${a.libelle} » a été supprimée.`);
  };

  const rendrePrincipale = (a) =>
    executer(() => clientService.definirAdressePrincipale(a.id), `« ${a.libelle} » est maintenant votre adresse principale.`);

  return (
    <EspaceCompte titre="Mes adresses" intro="Choisissez l’une de ces adresses au moment de commander, ou ajoutez-en une nouvelle."
      action={!edition && <button className="btn btn--primaire" onClick={() => { setEdition('nouvelle'); setMessage(null); }}><Icone nom="plus" taille={18} /> Ajouter une adresse</button>}>
      {message && <Alerte type="succes">{message}</Alerte>}
      {erreur && <Alerte type="erreur" titre="Opération impossible">{erreur.message}</Alerte>}

      {edition && (
        <form className="carte" onSubmit={enregistrer} key={edition === 'nouvelle' ? 'nouvelle' : edition.id}>
          <h3>{edition === 'nouvelle' ? 'Nouvelle adresse' : `Modifier « ${edition.libelle} »`}</h3>
          <FormulaireAdresse prefixe="edit" valeur={edition === 'nouvelle' ? {} : edition} />
          <label className="case"><input type="checkbox" name="principale" defaultChecked={edition.estPrincipale}
            disabled={edition.estPrincipale} /> Utiliser comme adresse principale</label>
          <div className="actions">
            <button type="button" className="btn btn--tertiaire" onClick={() => setEdition(null)}>Annuler</button>
            <button className="btn btn--primaire">Enregistrer l’adresse</button>
          </div>
        </form>
      )}

      <Chargement etat={adresses}>
        {(liste) => (
          <div className="grille-adresses">
            {liste.map((a) => (
              <article key={a.id} className={`carte carte--adresse ${a.estPrincipale ? 'carte--principale' : ''}`}>
                {a.estPrincipale && <span className="badge badge--principale">Adresse principale</span>}
                <BlocAdresse adresse={a} />
                {!a.estPrincipale && (
                  <button className="lien-bouton carte--adresse__principale" onClick={() => rendrePrincipale(a)}>Définir comme adresse principale</button>
                )}
                {aSupprimer === a.id ? (
                  <div className="confirmation-suppression" role="alert">
                    <p>Supprimer l’adresse « {a.libelle} » ?</p>
                    <div className="actions actions--gauche">
                      <button className="btn btn--danger btn--petit" onClick={() => supprimer(a)}>Oui, supprimer</button>
                      <button className="btn btn--tertiaire btn--petit" onClick={() => setASupprimer(null)}>Annuler</button>
                    </div>
                  </div>
                ) : (
                  <div className="actions actions--gauche">
                    <button className="btn btn--secondaire btn--petit" onClick={() => { setEdition(a); setMessage(null); }}>Modifier</button>
                    <button className="btn btn--danger btn--petit" onClick={() => { setASupprimer(a.id); setMessage(null); }}
                      disabled={a.estPrincipale} title={a.estPrincipale ? 'Choisissez une autre adresse principale avant de la supprimer' : undefined}>
                      Supprimer
                    </button>
                  </div>
                )}
                {a.estPrincipale && <p className="petit carte--adresse__note">L’adresse principale ne peut pas être supprimée.</p>}
              </article>
            ))}
          </div>
        )}
      </Chargement>
    </EspaceCompte>
  );
}
