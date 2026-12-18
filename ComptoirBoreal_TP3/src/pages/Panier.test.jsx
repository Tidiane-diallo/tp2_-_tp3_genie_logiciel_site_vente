import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import Panier from './Panier';

// Les ViewModels (hooks) sont simulés : le test porte sur la vue du panier.
const etat = vi.hoisted(() => ({ panier: null, connecte: true }));
vi.mock('../hooks/usePanier', () => ({ usePanier: () => etat.panier }));
vi.mock('../hooks/useProduits', () => ({
  useStocks: () => ({ donnees: [{ id: 1, nom: 'Casque', quantiteDisponible: 42 }], chargement: false, erreur: null }),
}));
vi.mock('../contexte/SessionContexte', () => ({ useSession: () => ({ estConnecte: etat.connecte }) }));

const ligne = (quantite) => ({
  produitId: 1, nom: 'Casque', imageUrl: '/images/casque.jpg', prixUnitaire: 100, quantite, sousTotal: 100 * quantite,
});
const panierAvec = (quantite) => ({
  donnees: {
    lignes: [ligne(quantite)], nombreArticles: quantite, sousTotal: 100 * quantite,
    taxes: { tps: 0, tvq: 0, total: 0 }, totalAvantLivraison: 100 * quantite,
  },
  chargement: false,
  erreur: null,
  operation: { enCours: false, erreur: null },
  modifierQuantite: vi.fn(async () => {}),
  retirer: vi.fn(async () => {}),
  vider: vi.fn(async () => {}),
});

const stockInsuffisant = { stockInsuffisant: [{ produitId: 1, nom: 'Casque', quantiteDemandee: 60, quantiteDisponible: 42 }] };
const rendre = (state) => render(
  <MemoryRouter initialEntries={[{ pathname: '/panier', state }]}><Panier /></MemoryRouter>,
);

describe('Panier', () => {
  beforeEach(() => { etat.connecte = true; etat.panier = panierAvec(2); });

  it('borne la quantité au stock du produit (bogue 2)', () => {
    rendre();
    expect(screen.getByLabelText('Quantité de Casque')).toHaveAttribute('max', '42');
  });

  it('affiche un message dès la saisie au-delà du stock et envoie la quantité bornée (bogue 2)', async () => {
    const u = userEvent.setup();
    rendre();
    const champ = screen.getByLabelText('Quantité de Casque');
    await u.clear(champ);
    await u.type(champ, '60');
    expect(screen.getByRole('alert')).toHaveTextContent('Quantité maximale : 42');
    await u.tab();
    expect(etat.panier.modifierQuantite).toHaveBeenCalledWith(1, 42);
    expect(etat.panier.modifierQuantite).not.toHaveBeenCalledWith(1, 60);
  });

  it('l’alerte de stock disparaît quand le panier redevient valide (bogue 2)', () => {
    etat.panier = panierAvec(60);
    const { rerender } = rendre(stockInsuffisant);
    expect(screen.getByText(/Certains produits ne sont plus disponibles/)).toBeInTheDocument();

    etat.panier = panierAvec(42); // quantité corrigée, confirmée par le serveur
    rerender(<MemoryRouter initialEntries={[{ pathname: '/panier', state: stockInsuffisant }]}><Panier /></MemoryRouter>);
    expect(screen.queryByText(/Certains produits ne sont plus disponibles/)).not.toBeInTheDocument();
  });

  it('n’affiche pas « Connexion requise » à un client connecté (bogue 5)', () => {
    rendre();
    expect(screen.queryByText(/Connexion requise/)).not.toBeInTheDocument();
  });

  it('affiche « Connexion requise » sans session (bogue 5)', () => {
    etat.connecte = false;
    rendre();
    expect(screen.getByText(/Connexion requise/)).toBeInTheDocument();
  });
});
