document.addEventListener('DOMContentLoaded', function() {
    fetch('/api/Invoice')
   // ✅ route matches [Route("api/[controller]")]
        .then(resp => resp.json())   // ✅ fixed typo
        .then(data => {
            if (!data.items || data.items.length === 0) {
                document.getElementById('invoice-container').innerHTML = "No invoice found";
                return;
            }

            let html = '<ul>';
            data.items.forEach(item => {
                html += `<li>${item.name} - $${item.price}</li>`; // ✅ fixed typo
            });
            html += '</ul>';
            document.getElementById('invoice-container').innerHTML = html;
        })
        .catch(err => console.error("Failed to load invoice:", err)); // ✅ fixed typo
});
