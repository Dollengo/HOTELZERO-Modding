// HOTELZERO Documentation Main Client Scripts
(function () {
  // 1. Setup Code Block Copy Buttons
  document.querySelectorAll('.copy-btn').forEach((btn) => {
    btn.addEventListener('click', async () => {
      const codeWrapper = btn.closest('.code-block-wrapper');
      if (!codeWrapper) return;
      const codeEl = codeWrapper.querySelector('pre code');
      if (!codeEl) return;

      const codeText = codeEl.innerText;
      try {
        await navigator.clipboard.writeText(codeText);
        const originalText = btn.innerText;
        btn.innerText = 'Copied!';
        btn.style.color = '#10b981';
        btn.style.borderColor = '#10b981';

        setTimeout(() => {
          btn.innerText = originalText;
          btn.style.color = '';
          btn.style.borderColor = '';
        }, 2000);
      } catch (err) {
        console.error('Failed to copy code to clipboard', err);
      }
    });
  });

  // 2. Active TOC Scroll Spy
  const tocLinks = document.querySelectorAll('.toc-link');
  const headings = Array.from(document.querySelectorAll('.content-body h2, .content-body h3'));

  if (tocLinks.length > 0 && headings.length > 0) {
    function onScroll() {
      const scrollPos = window.scrollY + 100;
      let activeHeading = null;

      for (let i = headings.length - 1; i >= 0; i--) {
        if (headings[i].offsetTop <= scrollPos) {
          activeHeading = headings[i];
          break;
        }
      }

      if (activeHeading) {
        const id = activeHeading.getAttribute('id');
        tocLinks.forEach((link) => {
          if (link.getAttribute('href') === `#${id}`) {
            link.classList.add('active');
          } else {
            link.classList.remove('active');
          }
        });
      }
    }

    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();
  }

  // 3. Mobile Sidebar Toggle
  const mobileToggle = document.getElementById('mobileMenuToggle');
  const sidebar = document.querySelector('.docs-sidebar');

  if (mobileToggle && sidebar) {
    mobileToggle.addEventListener('click', () => {
      sidebar.classList.toggle('open');
    });

    // Close when clicking outside
    document.addEventListener('click', (e) => {
      if (sidebar.classList.contains('open') && !sidebar.contains(e.target) && e.target !== mobileToggle) {
        sidebar.classList.remove('open');
      }
    });
  }
})();
