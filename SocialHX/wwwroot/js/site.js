// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Highlight the navbar link of the section you are currently in
// (e.g. /Referrals, /Referrals/Edit/3 -> "Referrals" is highlighted).
document.querySelectorAll(".navbar .nav-link").forEach(function (link) {
    var section = link.pathname.replace(/\/Index$/i, "").toLowerCase();
    var here = location.pathname.toLowerCase();
    if (section !== "/" && (here === section || here.startsWith(section + "/"))) {
        link.classList.add("active");
    }
});
