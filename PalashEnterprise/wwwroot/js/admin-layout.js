/* =====================================================================
   Palash Enterprise — Admin Layout Behavior
   Shared chrome interactions only (sidebar drawer, user dropdown, logout).
   Page-specific logic (loading real data, forms, tables) belongs in its
   own page script, not here — keep this file layout-only.
   ===================================================================== */

document.addEventListener("DOMContentLoaded", function () {
  // ---- Mobile sidebar drawer ----
  const sidebar = document.getElementById("sidebar");
  const backdrop = document.getElementById("backdrop");
  const hamburger = document.getElementById("hamburger");

  if (hamburger && sidebar && backdrop) {
    hamburger.addEventListener("click", function () {
      sidebar.classList.add("show");
      backdrop.classList.add("show");
    });
    backdrop.addEventListener("click", function () {
      sidebar.classList.remove("show");
      backdrop.classList.remove("show");
    });
  }

  // ---- User dropdown menu ----
  const userDropWrap = document.getElementById("userDropWrap");
  const userDropBtn = document.getElementById("userDropBtn");

  if (userDropWrap && userDropBtn) {
    userDropBtn.addEventListener("click", function (e) {
      e.stopPropagation();
      userDropWrap.classList.toggle("open");
    });
    document.addEventListener("click", function (e) {
      if (!userDropWrap.contains(e.target)) userDropWrap.classList.remove("open");
    });
    document.addEventListener("keydown", function (e) {
      if (e.key === "Escape") userDropWrap.classList.remove("open");
    });
  }

  // ---- Logout ----
  // TODO: once real auth is wired up, replace this with a POST to the logout
  // endpoint (e.g. asp-controller="Account" asp-action="Logout") instead of a confirm() stub.
  const logoutBtn = document.getElementById("logoutBtn");
  if (logoutBtn) {
    logoutBtn.addEventListener("click", function () {
      if (confirm("Log out of Palash Enterprise?")) {
        window.location.href = "/"; // placeholder redirect until /Account/Logout exists
      }
    });
  }

  // ---- Highlight the active sidebar link based on current URL ----
  document.querySelectorAll(".nav-item[href]").forEach(function (link) {
    if (link.getAttribute("href") === window.location.pathname) {
      link.classList.add("active");
    }
  });
});

/// Small reusable toast, available to any page that includes this script.
function pmToast(message) {
  const t = document.createElement("div");
  t.textContent = message;
  t.style.cssText = "position:fixed; bottom:24px; left:50%; transform:translateX(-50%); background:#0F172A; color:#fff; font-size:12.5px; font-weight:600; padding:12px 20px; border-radius:12px; box-shadow:0 12px 28px rgba(0,0,0,0.25); z-index:99;";
  document.body.appendChild(t);
  setTimeout(function () { t.remove(); }, 2600);
}
