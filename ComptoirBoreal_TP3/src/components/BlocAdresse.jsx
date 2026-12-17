export default function BlocAdresse({ adresse }) {
  return (
    <address className="bloc-adresse">
      <strong>{adresse.libelle}</strong><br />
      {adresse.rue}<br />
      {adresse.ville}{adresse.province ? ` (${adresse.province})` : ''} {adresse.codePostal}
      {adresse.pays && <><br />{adresse.pays}</>}
    </address>
  );
}
