
window.googleTracking = (function () {
    let map = null;
    let markers = [];
    let polyline = null;    

    // map marker icons per WorkCode
    const iconMap = {
        "0": "http://maps.google.com/mapfiles/ms/icons/red-dot.png",
        "1": "http://maps.google.com/mapfiles/ms/icons/green-dot.png",
        "2": "http://maps.google.com/mapfiles/ms/icons/blue-dot.png",
        "default": "http://maps.google.com/mapfiles/ms/icons/yellow-dot.png"
    };





    function initMap(containerId) {
        const el = document.getElementById(containerId);
        if (!el) return;

        if (!map) {
            map = new google.maps.Map(el, {
                center: { lat: 20.5937, lng: 78.9629 },
                zoom: 5
            });
        }
    }

    function clearMarkers() {
        markers.forEach(m => m.setMap(null));
        markers = [];
        if (polyline) {
            polyline.setMap(null);
            polyline = null;
        }
    }

    // points: [{ lat: number, lng: number, title: string, work: string }]
    function updateMarkers(points) {
        if (!map) return;
        clearMarkers();

        if (!points || points.length === 0) return;

        const path = [];
        points.forEach(p => {
            const lat = parseFloat(p.lat);
            const lng = parseFloat(p.lng);
            if (isNaN(lat) || isNaN(lng)) return;

            path.push({ lat, lng });

            const workKey = (p.work ?? "").toString();
            const iconUrl = iconMap[workKey] || iconMap["default"];

            const marker = new google.maps.Marker({
                position: { lat, lng },
                map: map,
                title: p.title ?? "",
                icon: {
                    url: iconUrl
                }
            });

            markers.push(marker);
        });

        // Fit map viewport to markers
        if (markers.length === 1) {
            map.setCenter(markers[0].getPosition());
            map.setZoom(16);
        } else if (markers.length > 1) {
            const bounds = new google.maps.LatLngBounds();
            markers.forEach(m => bounds.extend(m.getPosition()));
            map.fitBounds(bounds);
        }

        // Draw polyline connecting points (optional)
        if (path.length > 1) {
            polyline = new google.maps.Polyline({
                path: path,
                geodesic: true,
                strokeColor: "#0000FF",
                strokeOpacity: 0.6,
                strokeWeight: 3,
                map: map
            });
        }
    }

    return {
        initMap,
        updateMarkers,
        clearMarkers
    };
})();