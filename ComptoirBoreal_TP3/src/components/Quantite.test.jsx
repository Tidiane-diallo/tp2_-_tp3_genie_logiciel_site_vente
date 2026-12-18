import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Quantite from './Quantite';

const rendre = (props = {}) => {
  const onChange = vi.fn();
  render(<Quantite id="qte" valeur={1} max={42} libelle="Casque" onChange={onChange} {...props} />);
  return { onChange, champ: screen.getByLabelText('Quantité de Casque') };
};

describe('Quantite (bogue 1)', () => {
  it('laisse le champ vide pendant la saisie : effacer puis taper 5 donne 5, pas 15', async () => {
    const u = userEvent.setup();
    const { champ, onChange } = rendre();
    await u.click(champ);
    await u.keyboard('{Backspace}');
    expect(champ).toHaveValue(null); // vide, pas ramené à 1
    await u.keyboard('5');
    expect(champ).toHaveValue(5);
    expect(onChange).not.toHaveBeenCalled(); // validé seulement au blur
    await u.tab();
    expect(onChange).toHaveBeenCalledWith(5);
  });

  it('une valeur négative est bornée au minimum au blur, sans devenir 13', async () => {
    const u = userEvent.setup();
    const { champ, onChange } = rendre({ valeur: 4 });
    await u.clear(champ);
    await u.type(champ, '-3');
    expect(champ).not.toHaveValue(13);
    await u.tab();
    expect(champ).toHaveValue(1);
    expect(onChange).toHaveBeenLastCalledWith(1);
  });

  it('un champ laissé vide reprend la dernière valeur valide', async () => {
    const u = userEvent.setup();
    const { champ, onChange } = rendre({ valeur: 3 });
    await u.clear(champ);
    await u.tab();
    expect(champ).toHaveValue(3);
    expect(onChange).not.toHaveBeenCalled();
  });

  it('au-delà du stock : message dès la saisie, puis borné au maximum', async () => {
    const u = userEvent.setup();
    const { champ, onChange } = rendre();
    await u.clear(champ);
    await u.type(champ, '60');
    expect(screen.getByRole('alert')).toHaveTextContent('Quantité maximale : 42');
    expect(champ).toHaveAttribute('aria-invalid', 'true');
    expect(champ).toHaveAttribute('aria-describedby', 'qte-message');
    await u.keyboard('{Enter}');
    expect(champ).toHaveValue(42);
    expect(onChange).toHaveBeenCalledWith(42);
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });

  it('les boutons − / + restent bornés', async () => {
    const u = userEvent.setup();
    const { champ } = rendre({ valeur: 2, max: 3 });
    const plus = screen.getByRole('button', { name: /Augmenter/ });
    const moins = screen.getByRole('button', { name: /Diminuer/ });
    await u.click(plus);
    expect(champ).toHaveValue(3);
    expect(plus).toBeDisabled();
    await u.click(moins); await u.click(moins);
    expect(champ).toHaveValue(1);
    expect(moins).toBeDisabled();
  });
});
