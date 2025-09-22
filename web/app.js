// Ange din Function App-bas-URL här:
const API_BASE_URL = localStorage.getItem('apiBaseUrl') || 'https://func-besok-dev.azurewebsites.net/api';

document.getElementById('registerForm').addEventListener('submit', async (e) => {
  e.preventDefault();
  const body = {
    name: document.getElementById('name').value,
    email: document.getElementById('email').value,
    company: document.getElementById('company').value,
    hostEmail: document.getElementById('host').value,
    purpose: document.getElementById('purpose').value,
  };
  const resp = await fetch(`${API_BASE_URL}/visitors?code=${prompt('Skriv din Function Key (kvar i minnet i denna session):')}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  });
  if (!resp.ok) { alert('Fel vid registrering'); return; }
  alert('Registrerad!');
  loadActive();
});

async function loadActive() {
  const resp = await fetch(`${API_BASE_URL}/visits?active=true&code=${prompt('Function Key för läsning:', '')}`);
  const list = document.getElementById('list');
  list.innerHTML = '';
  if (!resp.ok) { list.innerHTML = '<li>Kunde inte hämta</li>'; return; }
  const data = await resp.json();
  for (const v of data) {
    const li = document.createElement('li');
    li.textContent = `#${v.Id} – Checkad in ${new Date(v.CheckInUtc).toLocaleString()} av ${v.HostEmail}`;
    const btn = document.createElement('button'); btn.textContent='Checka ut';
    btn.onclick = async () => {
      const r = await fetch(`${API_BASE_URL}/visits/${v.Id}/checkout?code=${prompt('Function Key för checkout:', '')}`, { method:'POST' });
      if (r.ok) { li.remove(); } else { alert('Gick inte att checka ut'); }
    };
    li.appendChild(document.createTextNode(' '));
    li.appendChild(btn);
    list.appendChild(li);
  }
}
