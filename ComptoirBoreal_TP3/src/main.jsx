import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter, HashRouter } from 'react-router-dom';
import { SessionFournisseur } from './contexte/SessionContexte';
import { PanierFournisseur } from './contexte/PanierContexte';
import App from './App';
import './styles.css';

// HashRouter seulement pour un aperçu hébergé (VITE_ROUTEUR=hash) ; BrowserRouter sinon.
const Routeur = import.meta.env.VITE_ROUTEUR === 'hash' ? HashRouter : BrowserRouter;

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <Routeur>
      <SessionFournisseur>
        <PanierFournisseur>
          <App />
        </PanierFournisseur>
      </SessionFournisseur>
    </Routeur>
  </StrictMode>,
);
