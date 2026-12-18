import { useState } from 'react';
import Icone from './Icone';

/**
 * Sélecteur de quantité − / + (cibles plus larges qu'un champ numérique seul, utilisable au clavier).
 * Pendant la saisie, le champ peut être temporairement vide ou hors bornes : la valeur n'est validée
 * et bornée (min, max) qu'à la perte du focus ou sur Entrée. Les boutons − / + restent bornés.
 */
export default function Quantite({ id, valeur, min = 1, max, onChange, libelle, desactive }) {
  const [actuelle, setActuelle] = useState(valeur ?? min);
  const [texte, setTexte] = useState(String(valeur ?? min));
  const borner = (n) => Math.max(min, max ? Math.min(max, n) : n);

  const changer = (n) => {
    const borne = borner(n);
    setActuelle(borne);
    setTexte(String(borne));
    if (borne !== actuelle) onChange?.(borne);
  };

  /** Validation de la saisie : un champ vide ou illisible reprend la dernière valeur valide. */
  const valider = () => {
    const n = Number.parseInt(texte, 10);
    if (Number.isNaN(n)) { setTexte(String(actuelle)); return; }
    changer(n);
  };

  // Message affiché dès la saisie (avant la validation au blur).
  const saisie = Number.parseInt(texte, 10);
  const affichee = texte.trim() === '' ? actuelle : saisie;
  let message = null;
  if (max && affichee > max) message = `Quantité maximale : ${max} (stock disponible).`;
  else if (texte.trim() !== '' && (Number.isNaN(saisie) || saisie < min)) message = `Quantité minimale : ${min}.`;
  const idMessage = id ? `${id}-message` : undefined;

  return (
    <div className="quantite-bloc">
      <div className="quantite">
        <button type="button" onClick={() => changer(actuelle - 1)} disabled={desactive || actuelle <= min}
          aria-label={`Diminuer la quantité${libelle ? ` de ${libelle}` : ''}`}><Icone nom="moins" taille={16} /></button>
        <input id={id} type="number" inputMode="numeric" min={min} max={max} value={texte} disabled={desactive}
          aria-label={libelle ? `Quantité de ${libelle}` : undefined}
          aria-invalid={message ? true : undefined}
          aria-describedby={message ? idMessage : undefined}
          onChange={(e) => setTexte(e.target.value)}
          onBlur={valider}
          onKeyDown={(e) => { if (e.key === 'Enter') { e.preventDefault(); valider(); } }} />
        <button type="button" onClick={() => changer(actuelle + 1)} disabled={desactive || (max && actuelle >= max)}
          aria-label={`Augmenter la quantité${libelle ? ` de ${libelle}` : ''}`}><Icone nom="plus" taille={16} /></button>
      </div>
      {message && <small id={idMessage} className="champ__erreur" role="alert">{message}</small>}
    </div>
  );
}
