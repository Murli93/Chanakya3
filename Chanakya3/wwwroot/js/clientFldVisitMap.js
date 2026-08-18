window.clientFldVisitMap = (function () {

    let map;
    let markers = [];

    function initMap(elementId) {
        const el = document.getElementById(elementId);

        if (!window.google || !window.google.maps) {
            console.log("Google not loaded");
            return;
        }

        map = new google.maps.Map(el, {
            center: { lat: 20.5937, lng: 78.9629 },
            zoom: 5
        });
    }

    function clearMarkers() {
        markers.forEach(m => m.setMap(null));
        markers = [];
    }

    function showMultipleLocations(points) {

        clearMarkers();

        const bounds = new google.maps.LatLngBounds();
        const geocoder = new google.maps.Geocoder();

        points.forEach((p, index) => {

            const marker = new google.maps.Marker({
                position: {
                    lat: Number(p.lat),
                    lng: Number(p.lng)
                },
                map: map,
                label: (index + 1).toString()
            });

            marker.addListener("mouseover", () => {

                geocoder.geocode(
                    {
                        location: {
                            lat: Number(p.lat),
                            lng: Number(p.lng)
                        }
                    },
                    (results, status) => {

                        let address = "Address not found";

                        if (status === "OK" && results[0]) {
                            address = results[0].formatted_address;
                        }

                        const infoWindow = new google.maps.InfoWindow({
                            content: `
                            <div style="min-width:300px">
                                <b>${p.title || ""}</b><br/>
                                <b>Time:</b> ${p.time || ""}<br/>
                                <b>Address:</b> ${address}
                            </div>
                        `
                        });

                        infoWindow.open(map, marker);
                    }
                );
            });

            bounds.extend(marker.getPosition());
            markers.push(marker);
        });

        map.fitBounds(bounds);
    }

    return {
        initMap,
        showMultipleLocations
    };
})();