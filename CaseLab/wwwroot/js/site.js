function getElement(id) {
  return document.getElementById(id);
}

function openCart() {
  getElement("cart-overlay").classList.add("open");
  getElement("cart-panel").classList.add("open");
  getElement("cart-panel").setAttribute("aria-hidden", "false");
}

function closeCart() {
  getElement("cart-overlay").classList.remove("open");
  getElement("cart-panel").classList.remove("open");
  getElement("cart-panel").setAttribute("aria-hidden", "true");
}

getElement("open-cart").addEventListener("click", openCart);
getElement("close-cart").addEventListener("click", closeCart);
getElement("cart-overlay").addEventListener("click", closeCart);

getElement("menu-button").addEventListener("click", function () {
  const menu = getElement("mobile-nav");
  const isOpen = menu.classList.toggle("open");
  this.setAttribute("aria-expanded", String(isOpen));
});

document.addEventListener("keydown", function (event) {
  if (event.key === "Escape") closeCart();
});

if (new URLSearchParams(window.location.search).get("cart") === "open") {
  openCart();
}
