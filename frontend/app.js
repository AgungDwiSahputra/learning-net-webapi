// ES6 module for interacting with the Store API and updating the UI.

const API_URL = 'http://localhost:5000/api/stores';

let stores = [];
let map;
let markers = [];

// Fetch all stores from the API and render them.
async function fetchStores() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        stores = await response.json();
        renderTable(stores);
    } catch (error) {
        console.error('Error fetching stores:', error);
    }
}

// Render the table body based on the provided data array.
function renderTable(data) {
    const tbody = document.querySelector('#storesTable tbody');
    tbody.innerHTML = '';
    data.forEach(store => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>${store.id}</td>
            <td>${store.namaToko}</td>
            <td>${store.alamatToko}</td>
            <td>${store.keterangan ?? ''}</td>
            <td>${store.latitude}</td>
            <td>${store.longitude}</td>
            <td>${new Date(store.createDate).toLocaleString()}</td>
            <td>
                <button class="action-btn edit" data-id="${store.id}">Edit</button>
                <button class="action-btn delete" data-id="${store.id}">Delete</button>
            </td>
        `;
        tbody.appendChild(tr);
    });
    renderMap(data);
}

// Initialize the map
function initMap() {
    map = L.map('map').setView([-6.2, 106.816666], 10); // Default to Jakarta area
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '© OpenStreetMap contributors'
    }).addTo(map);
}

// Render markers on the map
function renderMap(data) {
    // Clear existing markers
    markers.forEach(marker => map.removeLayer(marker));
    markers = [];

    data.forEach(store => {
        const marker = L.marker([store.latitude, store.longitude])
            .addTo(map)
            .bindPopup(`<b>${store.namaToko}</b><br>${store.alamatToko}`);
        markers.push(marker);
    });

    // Fit map to markers if there are any
    if (markers.length > 0) {
        const group = new L.featureGroup(markers);
        map.fitBounds(group.getBounds());
    }
}

// Filter table rows based on the filter input.
function handleFilter() {
    const filter = document.getElementById('filterInput').value.trim().toLowerCase();
    const filtered = stores.filter(store =>
        store.namaToko.toLowerCase().includes(filter) ||
        store.alamatToko.toLowerCase().includes(filter)
    );
    renderTable(filtered);
    renderMap(filtered);
}

// Reset the form to its default state.
function resetForm() {
    document.getElementById('store-form').reset();
    document.getElementById('store-id').value = '';
    document.getElementById('form-title').textContent = 'Tambah Toko';
    document.getElementById('submitBtn').textContent = 'Simpan';
    document.getElementById('cancelBtn').hidden = true;
}

// Populate the form with existing store data for editing.
function populateForm(id) {
    const store = stores.find(s => s.id === id);
    if (!store) return;
    document.getElementById('store-id').value = store.id;
    document.getElementById('namaToko').value = store.namaToko;
    document.getElementById('alamatToko').value = store.alamatToko;
    document.getElementById('keterangan').value = store.keterangan ?? '';
    document.getElementById('latitude').value = store.latitude;
    document.getElementById('longitude').value = store.longitude;
    document.getElementById('form-title').textContent = 'Ubah Toko';
    document.getElementById('submitBtn').textContent = 'Update';
    document.getElementById('cancelBtn').hidden = false;
}

// Handle form submission for creating or updating a store.
async function handleSubmit(event) {
    event.preventDefault();
    const id = parseInt(document.getElementById('store-id').value, 10);
    const storeData = {
        id: id,
        namaToko: document.getElementById('namaToko').value.trim(),
        alamatToko: document.getElementById('alamatToko').value.trim(),
        keterangan: document.getElementById('keterangan').value.trim() || null,
        latitude: parseFloat(document.getElementById('latitude').value),
        longitude: parseFloat(document.getElementById('longitude').value)
    };
    try {
        if (id) {
            // Update existing store
            await fetch(`${API_URL}/${id}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(storeData)
            });
        } else {
            // Create new store
            await fetch(API_URL, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(storeData)
            });
        }
        await fetchStores();
        resetForm();
    } catch (error) {
        console.error('Error saving store:', error);
    }
}

// Delete a store by id.
async function deleteStore(id) {
    if (!confirm('Yakin ingin menghapus toko ini?')) {
        return;
    }
    try {
        await fetch(`${API_URL}/${id}`, {
            method: 'DELETE'
        });
        await fetchStores();
    } catch (error) {
        console.error('Error deleting store:', error);
    }
}

// Attach event listeners on page load.
document.addEventListener('DOMContentLoaded', () => {
    initMap();
    fetchStores();
    document.getElementById('store-form').addEventListener('submit', handleSubmit);
    document.getElementById('filterInput').addEventListener('input', handleFilter);
    document.getElementById('cancelBtn').addEventListener('click', resetForm);

    // Delegate edit and delete button clicks to the table body
    document.querySelector('#storesTable tbody').addEventListener('click', (event) => {
        const target = event.target;
        if (target.classList.contains('edit')) {
            const id = parseInt(target.getAttribute('data-id'), 10);
            populateForm(id);
        } else if (target.classList.contains('delete')) {
            const id = parseInt(target.getAttribute('data-id'), 10);
            deleteStore(id);
        }
    });
});