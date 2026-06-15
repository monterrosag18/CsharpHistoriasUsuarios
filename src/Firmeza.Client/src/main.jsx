import React, { useEffect, useMemo, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { api } from './services/api';
import './styles/app.css';

const emptyLogin = { email: '', password: '' };
const emptyRegister = { fullName: '', document: '', email: '', phone: '', address: '', age: 18, password: '' };

const productImages = {
  cemento: 'https://images.unsplash.com/photo-1621905252507-b35492cc74b4?auto=format&fit=crop&w=900&q=80',
  ladrillo: 'https://images.unsplash.com/photo-1590608897129-79da98d1598a?auto=format&fit=crop&w=900&q=80',
  bloque: 'https://images.unsplash.com/photo-1581094794329-c8112a89af12?auto=format&fit=crop&w=900&q=80',
  arena: 'https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=900&q=80',
  grava: 'https://images.unsplash.com/photo-1518005020951-eccb494ad742?auto=format&fit=crop&w=900&q=80',
  varilla: 'https://images.unsplash.com/photo-1581093458791-9f3c3b47767f?auto=format&fit=crop&w=900&q=80',
  herramienta: 'https://images.unsplash.com/photo-1581147036324-c1c89c2c8b5c?auto=format&fit=crop&w=900&q=80',
  pintura: 'https://images.unsplash.com/photo-1562259949-e8e7689d7828?auto=format&fit=crop&w=900&q=80',
  madera: 'https://images.unsplash.com/photo-1615874694520-474822394e73?auto=format&fit=crop&w=900&q=80',
  default: 'https://images.unsplash.com/photo-1504917595217-d4dc5ebe6122?auto=format&fit=crop&w=900&q=80'
};

function App() {
  const [auth, setAuth] = useState(() => JSON.parse(localStorage.getItem('firmeza_auth') || 'null'));
  const [mode, setMode] = useState('login');
  const [login, setLogin] = useState(emptyLogin);
  const [register, setRegister] = useState(emptyRegister);
  const [products, setProducts] = useState([]);
  const [cart, setCart] = useState([]);
  const [history, setHistory] = useState([]);
  const [profile, setProfile] = useState(null);
  const [profileDraft, setProfileDraft] = useState(null);
  const [activeView, setActiveView] = useState('shop');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [query, setQuery] = useState('');

  useEffect(() => {
    if (!auth?.token) return;
    loadCustomerData(auth.token);
  }, [auth]);

  async function loadCustomerData(token = auth?.token) {
    if (!token) return;
    try {
      const [productData, profileData, saleData] = await Promise.all([
        api('/api/products', { token }),
        api('/api/profile', { token }),
        api('/api/sales/my', { token })
      ]);
      setProducts(productData);
      setProfile(profileData);
      setProfileDraft(profileData);
      setHistory(saleData);
      setError('');
    } catch (err) {
      setError(err.message);
    }
  }

  const totals = useMemo(() => {
    const subtotal = cart.reduce((sum, item) => sum + item.price * item.quantity, 0);
    const tax = Math.round(subtotal * 0.19);
    return { subtotal, tax, total: subtotal + tax };
  }, [cart]);

  const filtered = products.filter(product =>
    `${product.name} ${product.category}`.toLowerCase().includes(query.toLowerCase())
  );

  async function submitLogin(event) {
    event.preventDefault();
    setError('');
    try {
      const response = await api('/api/auth/login', { method: 'POST', body: login });
      localStorage.setItem('firmeza_auth', JSON.stringify(response));
      setAuth(response);
      setActiveView('shop');
      setMessage('Sesion iniciada correctamente.');
    } catch (err) {
      setError(err.message);
    }
  }

  async function submitRegister(event) {
    event.preventDefault();
    setError('');
    try {
      const response = await api('/api/auth/register', { method: 'POST', body: { ...register, age: Number(register.age) } });
      localStorage.setItem('firmeza_auth', JSON.stringify(response));
      setAuth(response);
      setActiveView('shop');
      setMessage('Registro completado. Bienvenido a Firmeza.');
    } catch (err) {
      setError(err.message);
    }
  }

  function addToCart(product) {
    setCart(current => {
      const found = current.find(item => item.id === product.id);
      if (found) {
        return current.map(item => item.id === product.id ? { ...item, quantity: item.quantity + 1 } : item);
      }
      return [...current, { ...product, quantity: 1 }];
    });
  }

  function changeQuantity(productId, delta) {
    setCart(current => current
      .map(item => item.id === productId ? { ...item, quantity: Math.max(1, item.quantity + delta) } : item)
      .filter(item => item.quantity > 0));
  }

  function removeFromCart(productId) {
    setCart(current => current.filter(item => item.id !== productId));
  }

  async function checkout() {
    if (cart.length === 0) return;
    setError('');
    try {
      const sale = await api('/api/sales', {
        method: 'POST',
        token: auth.token,
        body: {
          customerId: profile?.id ?? auth.customerId,
          items: cart.map(item => ({ productId: item.id, quantity: item.quantity }))
        }
      });
      setCart([]);
      setMessage(`Compra ${sale.number} registrada. El recibo quedo disponible en tu historial.`);
      await loadCustomerData();
      setActiveView('history');
    } catch (err) {
      setError(err.message);
    }
  }

  async function saveProfile(event) {
    event.preventDefault();
    setError('');
    try {
      await api('/api/profile', {
        method: 'PUT',
        token: auth.token,
        body: {
          fullName: profileDraft.fullName,
          phone: profileDraft.phone,
          address: profileDraft.address,
          age: Number(profileDraft.age)
        }
      });
      setMessage('Perfil actualizado correctamente.');
      await loadCustomerData();
    } catch (err) {
      setError(err.message);
    }
  }

  function logout() {
    localStorage.removeItem('firmeza_auth');
    setAuth(null);
    setCart([]);
    setHistory([]);
    setProfile(null);
  }

  if (!auth) {
    return (
      <main className="auth-screen">
        <section className="auth-panel">
          <div>
            <p className="eyebrow">Materiales de construccion</p>
            <h1>Firmeza</h1>
            <p>Compra cemento, agregados y mamposteria con historial, recibos y perfil de cliente.</p>
          </div>
          <div className="switcher">
            <button className={mode === 'login' ? 'active' : ''} onClick={() => setMode('login')}>Ingreso</button>
            <button className={mode === 'register' ? 'active' : ''} onClick={() => setMode('register')}>Registro</button>
          </div>
          {error && <div className="error-notice">{error}</div>}
          {mode === 'login' ? (
            <form onSubmit={submitLogin} className="form-grid">
              <input required placeholder="Correo" value={login.email} onChange={e => setLogin({ ...login, email: e.target.value })} />
              <input required minLength="8" placeholder="Contrasena" type="password" value={login.password} onChange={e => setLogin({ ...login, password: e.target.value })} />
              <button>Entrar</button>
            </form>
          ) : (
            <form onSubmit={submitRegister} className="form-grid">
              <input required placeholder="Nombre completo" value={register.fullName} onChange={e => setRegister({ ...register, fullName: e.target.value })} />
              <input required placeholder="Documento" value={register.document} onChange={e => setRegister({ ...register, document: e.target.value })} />
              <input required placeholder="Correo" value={register.email} onChange={e => setRegister({ ...register, email: e.target.value })} />
              <input required placeholder="Telefono" value={register.phone} onChange={e => setRegister({ ...register, phone: e.target.value })} />
              <input placeholder="Direccion" value={register.address} onChange={e => setRegister({ ...register, address: e.target.value })} />
              <input required min="0" max="120" placeholder="Edad" type="number" value={register.age} onChange={e => setRegister({ ...register, age: e.target.value })} />
              <input required minLength="8" placeholder="Contrasena: ejemplo Cliente123*" type="password" value={register.password} onChange={e => setRegister({ ...register, password: e.target.value })} />
              <button>Crear cuenta</button>
            </form>
          )}
        </section>
      </main>
    );
  }

  return (
    <main className="shop-shell">
      <header className="shop-header">
        <div>
          <p className="eyebrow">Portal cliente</p>
          <h1>Firmeza</h1>
        </div>
        <nav className="client-nav">
          <button className={activeView === 'shop' ? 'active' : ''} onClick={() => setActiveView('shop')}>Comprar</button>
          <button className={activeView === 'history' ? 'active' : ''} onClick={() => setActiveView('history')}>Historial</button>
          <button className={activeView === 'profile' ? 'active' : ''} onClick={() => setActiveView('profile')}>Perfil</button>
        </nav>
        <div className="session">
          <span>{profile?.fullName ?? auth.fullName}</span>
          <button onClick={logout}>Salir</button>
        </div>
      </header>

      {message && <div className="notice">{message}</div>}
      {error && <div className="error-notice">{error}</div>}

      {activeView === 'shop' && (
        <>
          <section className="hero-band">
            <img src="https://images.unsplash.com/photo-1504917595217-d4dc5ebe6122?auto=format&fit=crop&w=1600&q=80" alt="Materiales de construccion" />
            <div>
              <p className="eyebrow">Compra directa</p>
              <h2>Materiales listos para tu obra</h2>
              <p>Agrega productos al carrito, confirma la compra y consulta el recibo desde tu historial.</p>
              <div className="hero-stats">
                <span><strong>{products.length}</strong> productos</span>
                <span><strong>{history.length}</strong> compras</span>
                <span><strong>{cart.length}</strong> en carrito</span>
              </div>
            </div>
          </section>
          <section className="catalog-toolbar">
            <input placeholder="Buscar productos por nombre o categoria" value={query} onChange={e => setQuery(e.target.value)} />
          </section>
          <section className="shop-grid">
            <div className="products-grid">
              {filtered.map(product => (
                <article className="product-card" key={product.id}>
                  <img src={imageFor(product)} alt={product.name} />
                  <div className="product-body">
                    <span className="category-pill">{product.category}</span>
                    <h2>{product.name}</h2>
                    <p>{product.description}</p>
                    <div className="product-meta">
                      <strong>{money(product.price)}</strong>
                      <span>{product.stock} {product.unit}</span>
                    </div>
                    <button onClick={() => addToCart(product)}>Agregar</button>
                  </div>
                </article>
              ))}
            </div>
            <CartPanel cart={cart} totals={totals} onQuantity={changeQuantity} onRemove={removeFromCart} onCheckout={checkout} />
          </section>
        </>
      )}

      {activeView === 'history' && <HistoryView history={history} />}

      {activeView === 'profile' && profileDraft && (
        <section className="profile-panel">
          <div>
            <p className="eyebrow">Datos de cliente</p>
            <h2>Mi perfil</h2>
            <p>Documento: <strong>{profile?.document}</strong></p>
            <p>Correo: <strong>{profile?.email}</strong></p>
          </div>
          <form onSubmit={saveProfile} className="profile-form">
            <label>Nombre completo<input value={profileDraft.fullName} onChange={e => setProfileDraft({ ...profileDraft, fullName: e.target.value })} /></label>
            <label>Telefono<input value={profileDraft.phone} onChange={e => setProfileDraft({ ...profileDraft, phone: e.target.value })} /></label>
            <label>Direccion<input value={profileDraft.address} onChange={e => setProfileDraft({ ...profileDraft, address: e.target.value })} /></label>
            <label>Edad<input type="number" min="0" max="120" value={profileDraft.age} onChange={e => setProfileDraft({ ...profileDraft, age: e.target.value })} /></label>
            <button>Guardar perfil</button>
          </form>
        </section>
      )}
    </main>
  );
}

function CartPanel({ cart, totals, onQuantity, onRemove, onCheckout }) {
  return (
    <aside className="cart-panel">
      <h2>Carrito</h2>
      {cart.length === 0 && <p className="muted">Aun no hay productos seleccionados.</p>}
      {cart.map(item => (
        <div className="cart-row" key={item.id}>
          <div>
            <span>{item.name}</span>
            <small>{money(item.price)} por unidad</small>
          </div>
          <div className="qty-controls">
            <button onClick={() => onQuantity(item.id, -1)}>-</button>
            <strong>{item.quantity}</strong>
            <button onClick={() => onQuantity(item.id, 1)}>+</button>
            <button className="ghost" onClick={() => onRemove(item.id)}>Quitar</button>
          </div>
        </div>
      ))}
      <div className="totals">
        <span>Subtotal <strong>{money(totals.subtotal)}</strong></span>
        <span>IVA <strong>{money(totals.tax)}</strong></span>
        <span>Total <strong>{money(totals.total)}</strong></span>
      </div>
      <button disabled={cart.length === 0} onClick={onCheckout}>Comprar</button>
    </aside>
  );
}

function HistoryView({ history }) {
  return (
    <section className="history-panel">
      <div className="history-head">
        <div>
          <p className="eyebrow">Compras realizadas</p>
          <h2>Historial</h2>
        </div>
        <strong>{history.length} compras</strong>
      </div>
      {history.length === 0 && <p className="muted">Cuando compres, tus recibos apareceran aqui.</p>}
      {history.map(sale => (
        <article className="order-card" key={sale.id}>
          <div>
            <span className="category-pill">{sale.number}</span>
            <h3>{new Date(sale.date).toLocaleDateString('es-CO', { dateStyle: 'medium' })}</h3>
            <p>{sale.details.map(detail => `${detail.quantity} x ${detail.productName}`).join(', ')}</p>
          </div>
          <div className="order-total">
            <strong>{money(sale.total)}</strong>
            {sale.receiptPath && <a href={`${import.meta.env.VITE_API_URL || 'http://localhost:5080'}${sale.receiptPath}`} target="_blank" rel="noreferrer">Ver recibo</a>}
          </div>
        </article>
      ))}
    </section>
  );
}

function imageFor(product) {
  const key = `${product?.name ?? ''} ${product?.category ?? ''}`.toLowerCase();
  if (key.includes('cement')) return productImages.cemento;
  if (key.includes('ladrillo')) return productImages.ladrillo;
  if (key.includes('bloque')) return productImages.bloque;
  if (key.includes('arena')) return productImages.arena;
  if (key.includes('grava') || key.includes('agregado')) return productImages.grava;
  if (key.includes('varilla') || key.includes('acero')) return productImages.varilla;
  if (key.includes('herramient')) return productImages.herramienta;
  if (key.includes('pintura')) return productImages.pintura;
  if (key.includes('madera')) return productImages.madera;
  return productImages.default;
}

function money(value) {
  return new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 0 }).format(value);
}

createRoot(document.getElementById('root')).render(<App />);
