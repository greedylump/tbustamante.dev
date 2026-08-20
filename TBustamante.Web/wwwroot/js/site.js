// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener('DOMContentLoaded', function () {
  var workspace = document.querySelector('.workspace');
  var back = document.getElementById('backToTop');
  if (!workspace || !back) return;

  // Show back-to-top when user scrolls down inside workspace
  workspace.addEventListener('scroll', function () {
    if (workspace.scrollTop > 300) {
      back.classList.add('show');
      back.setAttribute('aria-hidden', 'false');
    } else {
      back.classList.remove('show');
      back.setAttribute('aria-hidden', 'true');
    }
  });

  back.addEventListener('click', function () {
    workspace.scrollTo({ top: 0, behavior: 'smooth' });
    back.blur();
  });
});

// Disclosure toggles for Explorer groups
document.addEventListener('DOMContentLoaded', function () {
  var toggles = document.querySelectorAll('.disclosure-toggle');
  toggles.forEach(function (btn) {
    var group = btn.closest('.disclosure-group');
    if (!group) return;
    var childList = group.querySelector('.child-list');
    // initialize aria state
    var expanded = btn.getAttribute('aria-expanded') !== 'false';
    if (!expanded) childList.classList.add('collapsed');

    btn.addEventListener('click', function () {
      var isExpanded = btn.getAttribute('aria-expanded') === 'true';
      btn.setAttribute('aria-expanded', (!isExpanded).toString());
      if (isExpanded) {
        childList.classList.add('collapsed');
      } else {
        childList.classList.remove('collapsed');
      }
    });
  });
});
