// P8 — Choix de l'adresse et du mode de livraison ; vérification du stock avant de continuer
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import Chargement from '../components/Chargement';
import EtapesCommande from '../components/EtapesCommande';
import BlocAdresse from '../components/BlocAdresse';
import FormulaireAdresse, { lireAdresse } from '../components/FormulaireAdresse';
import Alerte from '../components/Alerte';
import * as clientService from '../services/clientService';
import ResumeMontants from '../components/ResumeMontants';
import { useAdresses } from '../hooks/useClient';
import { useModesLivraison, useRecapitulatif } from '../hooks/useCommandes';
import * as commandeService from '../services/commandeService';
import useTitre from '../hooks/useTitre';
import Icone from '../components/Icone';
import { montant } from '../utils/format';
import { estCodePostalValide } from '../utils/validation';

export default function Livraison() {
  const adresses = useAdresses();
  const modes = useModesLivraison();
  const [choixAdresse, setAdresseId] = useState(null);
  const [mode, setMode] = useState('Standard');
  const [erreur, setErreur] = useState(null);
  const [erreursAdresse, setErreursAdresse] = useState({});
  const principale = adresses.donnees?.find((a) => a.estPrincipale) ?? adresses.donnees?.[0];
  // Par défaut : l'adresse principale. Les montants ne dépendent pas de l'adresse.
  const adresseId = choixAdresse ?? (principale ? String(principale.id) : null);
  const recap = useRecapitulatif(mode, adresseId === 'nouvelle' ? principale?.id : adresseId);
  const [verification, setVerification] = useState(false);
  const naviguer = useNavigate();
  useTitre('Adresse et livraison');

  const continuer = async (e) => {
    e.preventDefault();
    setErreur(null); setErreursAdresse({});
    const nouvelle = adresseId === 'nouvelle' ? lireAdresse(e.target, 'cmd') : null;
    if (nouvelle && !estCodePostalValide(nouvelle.codePostal)) {
      setErreursAdresse({ codePostal: 'Code postal invalide. Format attendu : A1A 1A1.' });
      e.target.elements['cmd-cp']?.focus();
      return;
    }
    setVerification(true);
    try {
      await commandeService.verifierStock();   // 5.3 : le serveur vérifie les quantités avant le paiement
      let id = adresseId;
      if (nouvelle) {
        // L'adresse n'est ajoutée au carnet qu'une fois l'étape entièrement validée (stock vérifié).
        id = (await clientService.ajouterAdresse(nouvelle)).id;
      }
      naviguer(`/commande/recapitulatif?mode=${mode}&adresse=${id}`);
    } catch (err) {
      if (err.code === 'StockInsuffisant') naviguer('/panier', { state: { stockInsuffisant: err.details } });
      else setErreur(err);
    } finally { setVerification(false); }
  };

  return (
    <section>
      <EtapesCommande courante={1} />
      <h1>Adresse et mode de livraison</h1>
      {erreur && <Alerte type="erreur" titre="Impossible de continuer">{erreur.message}</Alerte>}

      <form className="disposition-panier" onSubmit={continuer}>
        <div>
          <fieldset className="carte">
            <legend>Adresse de livraison</legend>
            <Chargement etat={adresses}>
              {(liste) => (
                <div className="choix-liste">
                  {liste.map((a) => (
                    <label key={a.id} className={`choix ${adresseId === String(a.id) ? 'choix--actif' : ''}`}>
                      <input type="radio" name="adresse" value={a.id} checked={adresseId === String(a.id)}
                        onChange={(e) => setAdresseId(e.target.value)} />
                      <BlocAdresse adresse={a} />
                    </label>
                  ))}
                  <label className={`choix ${adresseId === 'nouvelle' ? 'choix--actif' : ''}`}>
                    <input type="radio" name="adresse" value="nouvelle" checked={adresseId === 'nouvelle'}
                      onChange={(e) => setAdresseId(e.target.value)} />
                    <span><strong>Saisir une nouvelle adresse</strong></span>
                  </label>
                  {adresseId === 'nouvelle' && (
                    <div className="sous-formulaire">
                      <FormulaireAdresse prefixe="cmd" erreurs={erreursAdresse} />
                      <p className="petit">Cette adresse sera aussi ajoutée à votre carnet d’adresses.</p>
                    </div>
                  )}
                </div>
              )}
            </Chargement>
            <Link to="/compte/adresses" className="lien-petit">Gérer mes adresses</Link>
          </fieldset>

          <fieldset className="carte">
            <legend>Mode de livraison</legend>
            <Chargement etat={modes}>
              {(liste) => (
                <div className="choix-liste">
                  {liste.map((m) => (
                    <label key={m.code} className={`choix ${mode === m.code ? 'choix--actif' : ''}`}>
                      <input type="radio" name="mode" value={m.code} checked={mode === m.code}
                        onChange={(e) => setMode(e.target.value)} />
                      <Icone nom={m.code === 'Express' ? 'horloge' : 'camion'} className="choix__icone" />
                      <span className="choix__texte"><strong>{m.libelle}</strong><span>{m.delai}</span></span>
                      <strong className="choix__prix">{montant(m.frais)}</strong>
                    </label>
                  ))}
                </div>
              )}
            </Chargement>
          </fieldset>
        </div>

        <aside className="carte resume">
          <h2>Montant de la commande</h2>
          <Chargement etat={recap}>
            {(r) => <ResumeMontants sousTotal={r.sousTotal} taxes={r.taxes} fraisLivraison={r.fraisLivraison} total={r.total} />}
          </Chargement>
          <button className="btn btn--primaire btn--bloc btn--grand" disabled={verification}>
            {verification ? 'Vérification des stocks…' : 'Continuer vers le récapitulatif'}
          </button>
          <Link to="/panier" className="btn btn--tertiaire btn--bloc"><Icone nom="retour" taille={16} /> Retour au panier</Link>
        </aside>
      </form>
    </section>
  );
}
