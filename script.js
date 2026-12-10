/* CASELAB - основните функции на сайта.
   Данните за продуктите се намират в products.js. */

// Намира HTML елемент по неговото id.
function getElement(id) {
  return document.getElementById(id);
}

// Преобразува число в цена, например 9.99 -> 9,99 €.
function formatPrice(number) {
  return number.toFixed(2).replace('.', ',') + ' €';
}

// Намира един продукт в масива products.
function findProduct(id) {
  return products.find(function (product) {
    return product.id === id;
  });
}

// Количката се пази в браузъра, за да не се губи при смяна на страница.
let cart = {};
try {
  cart = JSON.parse(localStorage.getItem('caselab-cart') || '{}');
  if (!cart || Array.isArray(cart) || typeof cart !== 'object') cart = {};
} catch (error) { cart = {}; }

function saveCart() {
  try { localStorage.setItem('caselab-cart', JSON.stringify(cart)); } catch (error) {}
  updateCartCount();
}

// HTML изглед на един продукт. Използва се на началната и в каталога.
function productCard(product) {
  return `
    <article class="product-card">
      <a href="product.html?id=${product.id}" class="product-photo">
        <img src="${product.image}" alt="Кейс ${product.name}" loading="lazy">
      </a>
      <div class="product-body">
        <span class="product-category">${product.category}</span>
        <h3><a href="product.html?id=${product.id}">${product.name}</a></h3>
        <p>${product.description}</p>
        <div class="product-bottom">
          <span class="product-price">${formatPrice(product.price)}</span>
          <button type="button" class="btn btn-small" data-add="${product.id}">Добави +</button>
        </div>
      </div>
    </article>`;
}

function showFeatured() {
  const box = getElement('featured-products');
  if (box) {
    box.innerHTML = products.slice(0, 4).map(productCard).join('');
  }
}

// Търсене, филтриране и сортиране в каталога.
function showCatalog() {
  const box = getElement('catalog-products');
  if (!box) return;

  const search = getElement('search-input').value.toLowerCase().trim();
  const category = getElement('category-select').value;
  const sort = getElement('sort-select').value;

  let result = products.filter(function (product) {
    const matchesName = product.name.toLowerCase().includes(search);
    const matchesCategory = category === 'Всички' || product.category === category;
    return matchesName && matchesCategory;
  });

  if (sort === 'low') result.sort(function (a, b) { return a.price - b.price; });
  if (sort === 'high') result.sort(function (a, b) { return b.price - a.price; });

  box.innerHTML = result.map(productCard).join('');
  getElement('result-count').textContent = 'Намерени продукти: ' + result.length;
  getElement('no-results').hidden = result.length > 0;
}

// Отваря избрания кейс според id в адреса, напр. product.html?id=lilac-dream.
function showProduct() {
  const box = getElement('product-details');
  if (!box) return;

  const id = new URLSearchParams(window.location.search).get('id');
  const product = findProduct(id);
  if (!product) {
    box.innerHTML = '<p>Продуктът не е намерен. <a href="catalog.html">Върни се към каталога.</a></p>';
    return;
  }

  document.title = product.name + ' | CaseLab';
  getElement('crumb-product').textContent = product.name;
  box.innerHTML = `
    <div class="product-image-large"><img src="${product.image}" alt="Кейс ${product.name}"></div>
    <div class="product-info">
      <p class="eyebrow">${product.category}</p>
      <h1>${product.name}</h1>
      <div class="big-price">${formatPrice(product.price)}</div>
      <p>${product.details}</p>
      <div class="product-specs">
        <div><span>Цвят</span><strong>${product.color}</strong></div>
        <div><span>Материал (примерен)</span><strong>${product.material}</strong></div>
        <div><span>Модел телефон</span><strong>iPhone 15 (примерен)</strong></div>
      </div>
      <button type="button" class="btn" data-add="${product.id}">Добави в количката</button>
      <p class="small-note">Илюстрацията и характеристиките са примерни. Няма реална продажба.</p>
    </div>`;

  const similar = products.filter(function (item) {
    return item.id !== product.id && item.category === product.category;
  }).slice(0, 4);
  getElement('similar-products').innerHTML = similar.map(productCard).join('');
}

// Количка: обект с id на продукта и неговото количество.
// Пример: { "lilac-dream": 2, "cherry-pop": 1 }.
function addToCart(id) {
  if (!findProduct(id)) return;
  cart[id] = (cart[id] || 0) + 1;
  saveCart();
  openCart();
}

function changeQuantity(id, amount) {
  if (!findProduct(id)) return;
  cart[id] = (cart[id] || 0) + amount;
  if (cart[id] <= 0) delete cart[id];
  saveCart();
  showCart();
}

function updateCartCount() {
  let count = 0;
  for (const product of products) count += Number(cart[product.id]) || 0;
  const counter = getElement('cart-count');
  if (counter) counter.textContent = count;
}

// Показва всички избрани продукти и общата цена.
function showCart() {
  const box = getElement('cart-items');
  let html = '';
  let total = 0;

  for (const product of products) {
    const quantity = cart[product.id] || 0;
    if (quantity === 0) continue;

    total += product.price * quantity;
    html += `
      <div class="cart-item">
        <img src="${product.image}" alt="${product.name}">
        <div><strong>${product.name}</strong><small>${formatPrice(product.price)} за брой</small>
          <div class="quantity">
            <button type="button" data-change="-1" data-id="${product.id}" aria-label="Намали">−</button>
            <span>${quantity}</span>
            <button type="button" data-change="1" data-id="${product.id}" aria-label="Увеличи">+</button>
          </div>
        </div>
      </div>`;
  }

  box.innerHTML = html || '<p class="muted">Количката е празна.</p>';
  getElement('cart-summary').innerHTML = html
    ? `<div class="cart-total"><span>Общо:</span><span>${formatPrice(total)}</span></div>
       <p class="small-note">Демонстрационна количка. Не се извършват плащания и поръчки.</p>`
    : '<p><a href="catalog.html" class="btn">Виж каталога</a></p>';
}

function openCart() {
  showCart();
  getElement('cart-overlay').classList.add('open');
  getElement('cart-panel').classList.add('open');
  getElement('cart-panel').setAttribute('aria-hidden', 'false');
}

function closeCart() {
  getElement('cart-overlay').classList.remove('open');
  getElement('cart-panel').classList.remove('open');
  getElement('cart-panel').setAttribute('aria-hidden', 'true');
}

// Настройва бутоните и формуляра след зареждане на страницата.
function startSite() {
  showFeatured();
  showCatalog();
  showProduct();
  updateCartCount();

  const search = getElement('search-input');
  if (search) {
    search.addEventListener('input', showCatalog);
    getElement('category-select').addEventListener('change', showCatalog);
    getElement('sort-select').addEventListener('change', showCatalog);
    getElement('reset-filters').addEventListener('click', function () {
      search.value = '';
      getElement('category-select').value = 'Всички';
      getElement('sort-select').value = 'default';
      showCatalog();
    });
  }

  // Един слушател обработва бутоните на продуктите и количествата.
  document.addEventListener('click', function (event) {
    const addButton = event.target.closest('[data-add]');
    const changeButton = event.target.closest('[data-change]');
    if (addButton) addToCart(addButton.dataset.add);
    if (changeButton) changeQuantity(changeButton.dataset.id, Number(changeButton.dataset.change));
  });

  getElement('open-cart').addEventListener('click', openCart);
  getElement('close-cart').addEventListener('click', closeCart);
  getElement('cart-overlay').addEventListener('click', closeCart);

  getElement('menu-button').addEventListener('click', function () {
    const menu = getElement('mobile-nav');
    const isOpen = menu.classList.toggle('open');
    this.setAttribute('aria-expanded', String(isOpen));
  });

  const contactForm = getElement('contact-form');
  if (contactForm) {
    contactForm.addEventListener('submit', function (event) {
      event.preventDefault();
      getElement('contact-result').textContent = 'Благодарим! Формулярът е попълнен успешно. Това е демонстрация – съобщението не е изпратено.';
      contactForm.reset();
    });
  }

  document.addEventListener('keydown', function (event) {
    if (event.key === 'Escape') closeCart();
  });
}

startSite();

/*
  ДЕМОНСТРАЦИОНЕН ВХОД (без сървър и база данни)
  Това не е реална защита на акаунт. Потребителят използва тестови данни.
  В localStorage пазим само дали е натиснал успешен вход, НЕ паролата.
*/
const demoEmail = 'demo@caselab.bg';
const demoPassword = 'Case1234';

function isLoggedIn() {
  try {
    return localStorage.getItem('caselab-demo-login') === 'yes';
  } catch (error) {
    return false;
  }
}

function showAccount() {
  const loggedIn = isLoggedIn();
  const headerLink = getElement('account-link');
  if (headerLink) headerLink.textContent = loggedIn ? 'Профил' : 'Вход';

  const guest = getElement('account-guest');
  const profile = getElement('account-profile');
  if (!guest || !profile) return;

  guest.hidden = loggedIn;
  profile.hidden = !loggedIn;
}

function startAccount() {
  showAccount();
  const form = getElement('login-form');
  if (!form) return; // Страниците без формуляр само показват Вход/Профил.

  const message = getElement('account-message');

  form.addEventListener('submit', function (event) {
    event.preventDefault();
    const email = getElement('login-email').value.trim().toLowerCase();
    const password = getElement('login-password').value;

    if (email === demoEmail && password === demoPassword) {
      try {
        localStorage.setItem('caselab-demo-login', 'yes');
      } catch (error) {
        message.textContent = 'Браузърът не позволява съхранение на данните. Опитай в друг браузър.';
        return;
      }
      form.reset();
      message.textContent = '';
      showAccount();
    } else {
      message.textContent = 'Невалиден имейл или парола. Използвай демонстрационните данни.';
    }
  });

  // Малко удобство при демонстрацията: попълва готовите тестови данни.
  getElement('fill-demo').addEventListener('click', function () {
    getElement('login-email').value = demoEmail;
    getElement('login-password').value = demoPassword;
    message.textContent = '';
  });

  getElement('logout-button').addEventListener('click', function () {
    try { localStorage.removeItem('caselab-demo-login'); } catch (error) {}
    showAccount();
  });
}

startAccount();
