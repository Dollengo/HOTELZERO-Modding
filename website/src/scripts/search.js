// HOTELZERO Documentation Search Engine
(function () {
  let searchIndex = null;
  let selectedIndex = -1;
  let currentResults = [];

  const backdrop = document.getElementById('searchModalBackdrop');
  const searchInput = document.getElementById('searchInput');
  const resultsContainer = document.getElementById('searchResults');
  const triggerBtn = document.getElementById('searchTriggerBtn');

  function openSearch() {
    if (!backdrop) return;
    backdrop.classList.add('open');
    if (searchInput) {
      searchInput.value = '';
      searchInput.focus();
    }
    renderResults([]);
    loadIndex();
  }

  function closeSearch() {
    if (!backdrop) return;
    backdrop.classList.remove('open');
    selectedIndex = -1;
  }

  async function loadIndex() {
    if (searchIndex) return;
    try {
      const basePath = document.body.getAttribute('data-base-path') || '';
      const res = await fetch(`${basePath}/search-index.json`);
      if (res.ok) {
        searchIndex = await res.json();
      }
    } catch (e) {
      console.warn('Could not load search index:', e);
    }
  }

  function performSearch(query) {
    if (!searchIndex || !query || query.trim().length === 0) {
      renderResults([]);
      return;
    }

    const q = query.trim().toLowerCase();
    const tokens = q.split(/\s+/).filter(t => t.length > 0);

    const matches = [];

    for (const item of searchIndex) {
      const titleLower = item.title.toLowerCase();
      const sectionLower = (item.section || '').toLowerCase();
      const contentLower = (item.content || '').toLowerCase();
      const catLower = (item.category || '').toLowerCase();

      let score = 0;

      for (const token of tokens) {
        if (titleLower.includes(token)) score += 50;
        if (sectionLower.includes(token)) score += 30;
        if (catLower.includes(token)) score += 10;
        if (contentLower.includes(token)) score += 5;
      }

      if (score > 0) {
        // Extract snippet
        let snippet = '';
        const idx = contentLower.indexOf(tokens[0]);
        if (idx !== -1) {
          const start = Math.max(0, idx - 40);
          const end = Math.min(item.content.length, idx + 100);
          snippet = (start > 0 ? '...' : '') + item.content.substring(start, end) + (end < item.content.length ? '...' : '');
        } else {
          snippet = item.content.substring(0, 100) + '...';
        }

        matches.push({
          ...item,
          score,
          snippet
        });
      }
    }

    matches.sort((a, b) => b.score - a.score);
    renderResults(matches.slice(0, 12), q);
  }

  function highlight(text, query) {
    if (!query) return text;
    const escaped = query.replace(/[-/\\^$*+?.()|[\]{}]/g, '\\$&');
    const regex = new RegExp(`(${escaped})`, 'gi');
    return text.replace(regex, '<mark>$1</mark>');
  }

  function renderResults(results, query = '') {
    currentResults = results;
    selectedIndex = results.length > 0 ? 0 : -1;

    if (!resultsContainer) return;

    if (results.length === 0) {
      if (searchInput && searchInput.value.trim().length > 0) {
        resultsContainer.innerHTML = '<div class="search-empty-state">No matching documentation articles found. Try another query.</div>';
      } else {
        resultsContainer.innerHTML = '<div class="search-empty-state">Type a query to search across HOTELZERO APIs, tools, manifests, and guides...</div>';
      }
      return;
    }

    const basePath = document.body.getAttribute('data-base-path') || '';

    const html = results.map((item, idx) => {
      const isSelected = idx === selectedIndex ? 'selected' : '';
      const displayTitle = highlight(item.title, query);
      const displaySection = item.section ? ` → ${highlight(item.section, query)}` : '';
      const displaySnippet = highlight(item.snippet, query);
      const targetUrl = item.url.startsWith('/') ? `${basePath}${item.url}` : `${basePath}/${item.url}`;

      return `
        <a href="${targetUrl}" class="search-result-item ${isSelected}" data-index="${idx}">
          <div class="result-header">
            <span class="result-title">${displayTitle}${displaySection}</span>
            <span class="result-category">${item.category || 'Docs'}</span>
          </div>
          <div class="result-snippet">${displaySnippet}</div>
        </a>
      `;
    }).join('');

    resultsContainer.innerHTML = html;
  }

  function updateSelection() {
    const items = resultsContainer.querySelectorAll('.search-result-item');
    items.forEach((item, idx) => {
      if (idx === selectedIndex) {
        item.classList.add('selected');
        item.scrollIntoView({ block: 'nearest' });
      } else {
        item.classList.remove('selected');
      }
    });
  }

  // Keyboard shortcut listeners
  window.addEventListener('keydown', (e) => {
    // Open on Ctrl+K, Cmd+K, or pressing '/' when not typing in an input
    if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
      e.preventDefault();
      openSearch();
    } else if (e.key === '/' && document.activeElement.tagName !== 'INPUT' && document.activeElement.tagName !== 'TEXTAREA') {
      e.preventDefault();
      openSearch();
    } else if (e.key === 'Escape' && backdrop && backdrop.classList.contains('open')) {
      e.preventDefault();
      closeSearch();
    } else if (backdrop && backdrop.classList.contains('open')) {
      if (e.key === 'ArrowDown') {
        e.preventDefault();
        if (currentResults.length > 0) {
          selectedIndex = (selectedIndex + 1) % currentResults.length;
          updateSelection();
        }
      } else if (e.key === 'ArrowUp') {
        e.preventDefault();
        if (currentResults.length > 0) {
          selectedIndex = (selectedIndex - 1 + currentResults.length) % currentResults.length;
          updateSelection();
        }
      } else if (e.key === 'Enter') {
        if (selectedIndex >= 0 && selectedIndex < currentResults.length) {
          e.preventDefault();
          const basePath = document.body.getAttribute('data-base-path') || '';
          const target = currentResults[selectedIndex];
          const targetUrl = target.url.startsWith('/') ? `${basePath}${target.url}` : `${basePath}/${target.url}`;
          window.location.href = targetUrl;
        }
      }
    }
  });

  if (triggerBtn) {
    triggerBtn.addEventListener('click', openSearch);
  }

  if (backdrop) {
    backdrop.addEventListener('click', (e) => {
      if (e.target === backdrop) closeSearch();
    });
  }

  if (searchInput) {
    searchInput.addEventListener('input', (e) => {
      performSearch(e.target.value);
    });
  }
})();
