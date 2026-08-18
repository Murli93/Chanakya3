// Simple Google Maps wrapper for Blazor: initMap(elementId), updateMarkers(points)
// points: [{ lat: number, lng: number, title: string }]
(function () {
    // Keep a reference to any existing global so we can extend/avoid clobbering useful properties.
    const existing = window.googleTracking;

    // Internal state for this helper
    let map = null;
    let markers = [];
    let polyline = null;
    let polylineGps = null; // polyline used for Ty="T" tracks (blue)
    let bounds = null;
    let ready = false;
    let queue = [];
    // arrow markers to indicate direction between consecutive points
    let arrowMarkers = [];

    // single infoWindow instance reused for marker popups
    let infoWindow = null;

    // scale control
    let scaleControl = null;

    // color constant
    const LIGHT_BLUE = '#ADD8E6';
    const BLUE = '#0000FF';

    function flushQueue() {
        ready = true;
        for (const fn of queue) {
            try { fn(); } catch (e) { console.error("googleTracking queued call failed", e); }
        }
        queue = [];
    }

    // Poll for google.maps for up to ~10s (fallback if callback isn't used)
    let attempts = 0;
    const maxAttempts = 40;
    const pollInterval = 250;
    const poller = setInterval(() => {
        attempts++;
        if (window.google && window.google.maps) {
            clearInterval(poller);
            flushQueue();
        } else if (attempts >= maxAttempts) {
            clearInterval(poller);
            console.warn("googleTracking: google.maps did not become available.");
        }
    }, pollInterval);

    // Provide a safe global callback usable with &callback=onGoogleMapsLoaded on the Maps script URL
    // Only overwrite if the current value is not a function.
    if (typeof window.onGoogleMapsLoaded !== "function") {
        window.onGoogleMapsLoaded = function () {
            if (window.google && window.google.maps) {
                clearInterval(poller);
                flushQueue();
            } else {
                console.warn("onGoogleMapsLoaded called but google.maps not present");
            }
        };
    } else {
        // If there is already a function, wrap it so both run (preserve existing behavior).
        const existingCallback = window.onGoogleMapsLoaded;
        window.onGoogleMapsLoaded = function () {
            try { existingCallback(); } catch (e) { console.warn("existing onGoogleMapsLoaded threw", e); }
            if (window.google && window.google.maps) {
                clearInterval(poller);
                flushQueue();
            }
        };
    }

    function ensure(fn) {
        if (ready) {
            fn();
        } else {
            queue.push(fn);
        }
    }

    function doInit(elementId, lat = 20.5937, lng = 78.9629, zoom = 5) {
        const el = document.getElementById(elementId);
        if (!el) return console.warn("googleTracking: element not found", elementId);

        if (!map) {
            map = new google.maps.Map(el, {
                center: { lat: lat, lng: lng },
                zoom: zoom,
                scaleControl: true,
                scaleControlOptions: {
                    position: google.maps.ControlPosition.BOTTOM_LEFT
                }
            });
            bounds = new google.maps.LatLngBounds();
            polyline = new google.maps.Polyline({
                path: [],
                geodesic: true,
                strokeColor: LIGHT_BLUE,
                strokeOpacity: 0.9,
                strokeWeight: 3
            });
            polyline.setMap(map);
            // ensure color persists even if polyline was previously created
            polyline.setOptions({ strokeColor: LIGHT_BLUE, strokeOpacity: 0.9, strokeWeight: 3 });

            // gps-specific polyline (for Ty="T"), lazily created when needed
            polylineGps = new google.maps.Polyline({
                path: [],
                geodesic: true,
                strokeColor: BLUE,
                strokeOpacity: 0.95,
                strokeWeight: 3
            });
            polylineGps.setMap(map);

            // single InfoWindow instance reused for marker clicks
            infoWindow = new google.maps.InfoWindow();

            // add custom scale control bar
            addCustomScaleControl();
        } else {
            google.maps.event.trigger(map, "resize");
        }
    }

    function addCustomScaleControl() {
        if (!map) return;

        // Create scale control container
        const scaleControlDiv = document.createElement('div');
        scaleControlDiv.id = 'googleTracking-scale-control';
        scaleControlDiv.style.cssText = `
            background: white;
            padding: 8px 12px;
            margin: 5px;
            border: 1px solid #ccc;
            border-radius: 2px;
            font-family: Roboto, Arial, sans-serif;
            font-size: 12px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            user-select: none;
            z-index: 50;
        `;

        // Scale bar container
        const scaleBarContainer = document.createElement('div');
        scaleBarContainer.style.cssText = `
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 6px;
        `;

        // Scale bar visual (line)
        const scaleBar = document.createElement('div');
        scaleBar.id = 'scale-bar';
        scaleBar.style.cssText = `
            height: 2px;
            background-color: #333;
            min-width: 50px;
        `;

        // Scale label
        const scaleLabel = document.createElement('div');
        scaleLabel.id = 'scale-label';
        scaleLabel.style.cssText = `
            font-weight: 500;
            color: #333;
            white-space: nowrap;
        `;

        scaleBarContainer.appendChild(scaleBar);
        scaleBarContainer.appendChild(scaleLabel);

        // Toggle button for metric/imperial
        const toggleBtn = document.createElement('button');
        toggleBtn.textContent = 'km';
        toggleBtn.style.cssText = `
            padding: 4px 8px;
            font-size: 11px;
            border: 1px solid #999;
            background: #f9f9f9;
            cursor: pointer;
            border-radius: 2px;
            transition: background 0.2s;
        `;

        let useKilometers = true;
        toggleBtn.addEventListener('mouseover', function() {
            this.style.backgroundColor = '#e9e9e9';
        });
        toggleBtn.addEventListener('mouseout', function() {
            this.style.backgroundColor = '#f9f9f9';
        });

        toggleBtn.addEventListener('click', function() {
            useKilometers = !useKilometers;
            toggleBtn.textContent = useKilometers ? 'km' : 'mi';
            updateScaleDisplay();
        });

        scaleControlDiv.appendChild(scaleBarContainer);
        scaleControlDiv.appendChild(toggleBtn);

        // Add to map
        map.controls[google.maps.ControlPosition.BOTTOM_LEFT].push(scaleControlDiv);

        // Update scale on zoom and idle
        function updateScaleDisplay() {
            const centerLat = map.getCenter().lat();
            const zoom = map.getZoom();

            // Calculate pixels per meter at the center of the map
            const metersPerPixel = (40075016.686 * Math.cos((centerLat * Math.PI) / 180)) / Math.pow(2, zoom + 8);

            // Target scale bar width: ~100px
            const targetPixels = 100;
            const metersRepresented = metersPerPixel * targetPixels;
            const kmRepresented = metersRepresented / 1000;
            const milesRepresented = kmRepresented * 0.621371;

            let displayValue, displayUnit, barWidth;

            if (useKilometers) {
                if (kmRepresented >= 1) {
                    displayValue = kmRepresented.toFixed(kmRepresented >= 10 ? 0 : 1);
                    displayUnit = 'km';
                } else {
                    displayValue = (kmRepresented * 1000).toFixed(0);
                    displayUnit = 'm';
                }
                barWidth = (useKilometers && kmRepresented >= 1) 
                    ? (100 / kmRepresented * (kmRepresented >= 1 ? 1 : kmRepresented))
                    : 100;
            } else {
                if (milesRepresented >= 1) {
                    displayValue = milesRepresented.toFixed(milesRepresented >= 10 ? 0 : 1);
                    displayUnit = 'mi';
                } else {
                    displayValue = (milesRepresented * 5280).toFixed(0);
                    displayUnit = 'ft';
                }
                barWidth = (milesRepresented >= 1)
                    ? (100 / milesRepresented * (milesRepresented >= 1 ? 1 : milesRepresented))
                    : 100;
            }

            const scaleBarEl = document.getElementById('scale-bar');
            const scaleLabelEl = document.getElementById('scale-label');

            if (scaleBarEl) scaleBarEl.style.width = Math.min(barWidth, 150) + 'px';
            if (scaleLabelEl) scaleLabelEl.textContent = `${displayValue} ${displayUnit}`;
        }

        // Listen for map changes
        map.addListener('zoom_changed', updateScaleDisplay);
        map.addListener('center_changed', updateScaleDisplay);

        // Initial update
        updateScaleDisplay();
    }

    function doClear() {
        if (markers.length) {
            markers.forEach(m => m.setMap(null));
            markers = [];
        }
        if (arrowMarkers.length) {
            arrowMarkers.forEach(a => a.setMap(null));
            arrowMarkers = [];
        }
        if (polyline) {
            polyline.setPath([]);
        }
        if (polylineGps) {
            polylineGps.setPath([]);
        }
        if (infoWindow) {
            try { infoWindow.close(); } catch (e) { /* ignore */ }
        }
        bounds = new google.maps.LatLngBounds();
    }

    function doUpdate(points) {
        if (!map) return console.warn("googleTracking.updateMarkers: map not initialized");
        doClear();
        if (!points || !points.length) return;

        const path = [];
        // store the LatLng objects separately so we can compute headings
        const latlngs = [];

        points.forEach((p, idx) => {
            // coerce values to numbers and validate — skip invalid points
            const lat = Number(p.lat);
            const lng = Number(p.lng);
            if (!isFinite(lat) || !isFinite(lng)) {
                console.warn(`googleTracking: skipping invalid point at index ${idx}`, p);
                return;
            }
            const pos = new google.maps.LatLng(lat, lng);
            const marker = new google.maps.Marker({
                position: pos,
                map: map,
                title: p.title || `Point ${idx + 1}`
            });
            markers.push(marker);
            path.push(pos);
            latlngs.push({ pos, title: p.title });
            bounds.extend(pos);
        });

        if (path.length) {
            // enforce desired polyline color/options again (covers case where polyline was created earlier)
            polyline.setOptions({ strokeColor: LIGHT_BLUE, strokeOpacity: 0.9, strokeWeight: 3 });
            polyline.setPath(path);
            // Add directional arrows for each segment using small symbol marker oriented with heading
            try {
                for (let i = 0; i < latlngs.length - 1; i++) {
                    const from = latlngs[i].pos;
                    const to = latlngs[i + 1].pos;
                    // compute heading (bearing) between points
                    let heading = 0;
                    try {
                        heading = google.maps.geometry.spherical.computeHeading(from, to);
                    } catch (ex) {
                        // geometry library might not be present; fallback to 0
                        heading = 0;
                    }
                    // compute midpoint for placement
                    const midLat = (from.lat() + to.lat()) / 2;
                    const midLng = (from.lng() + to.lng()) / 2;
                    const mid = new google.maps.LatLng(midLat, midLng);

                    // create a small arrow symbol oriented along heading
                    const arrowIcon = {
                        path: google.maps.SymbolPath.FORWARD_CLOSED_ARROW,
                        scale: 4,
                        fillColor: LIGHT_BLUE,
                        fillOpacity: 0.95,
                        strokeColor: LIGHT_BLUE,
                        strokeWeight: 1,
                        rotation: heading
                    };

                    // label/title use the later point's title (timestamp) if provided
                    const title = latlngs[i + 1].title || '';

                    const arrowMarker = new google.maps.Marker({
                        position: mid,
                        map: map,
                        icon: arrowIcon,
                        title: title,
                        optimized: false // ensure proper rotation rendering on some devices
                    });

                    arrowMarkers.push(arrowMarker);
                }
            } catch (ex) {
                console.warn("googleTracking: arrow markers creation failed", ex);
            }

            if (path.length === 1) {
                map.setCenter(path[0]);
                map.setZoom(15);
            } else {
                try {
                    map.fitBounds(bounds);
                } catch (ex) {
                    console.error("googleTracking: fitBounds failed", ex);
                }
            }
        }
    }

    // New: draw markers and a blue polyline/arrows only for Ty === "T".
    // points: [{ lat, lng, ty, log }] where log is a short time string like "HH:mm"
    function doUpdateGps(points) {
        if (!map) return console.warn("googleTracking.updateGpsMarkers: map not initialized");
        doClear();
        if (!points || !points.length) return;

        const pathT = [];      // only Ty === 'T'
        const allLatLngs = []; // used for bounds and optional other display
        const pointInfos = []; // collect points and metadata; we'll create markers in the desired order

        // First pass: validate and collect positions (do NOT create markers yet)
        points.forEach((p, idx) => {
            const lat = Number(p.lat);
            const lng = Number(p.lng);
            if (!isFinite(lat) || !isFinite(lng)) {
                console.warn(`googleTracking.updateGpsMarkers: skipping invalid point at index ${idx}`, p);
                return;
            }
            const pos = new google.maps.LatLng(lat, lng);
            const ty = (p.ty || '').toString().toUpperCase();
            const logText = p.log || p.Log || p.title || '';

            pointInfos.push({ pos, ty, logText, idx });

            bounds.extend(pos);
            allLatLngs.push(pos);

            if (ty === 'T') {
                pathT.push(pos);
            }
        });

        // Helper: determine triangle fill color from a logText containing a time "HH:mm"
        function triangleColorFromLog(log) {
            if (!log) return '#FF6000';
            const m = log.match(/(\d{1,2}):\d{2}/);
            if (!m) return '#FF6000';
            const hour = parseInt(m[1], 10);
            if (Number.isNaN(hour)) return '#FF6000';
            if (hour <= 11) return '#0099FF';
            if (hour <= 16) return '#FFCCCC';
            return '#FF6000';
        }

        // 1) Draw blue polyline for Ty === 'T' (Line Path)
        if (pathT.length) {
            if (!polylineGps) {
                polylineGps = new google.maps.Polyline({
                    path: [],
                    geodesic: true,
                    strokeColor: BLUE,
                    strokeOpacity: 0.95,
                    strokeWeight: 3
                });
                polylineGps.setMap(map);
            }
            polylineGps.setOptions({ strokeColor: BLUE, strokeOpacity: 0.95, strokeWeight: 3 });
            polylineGps.setPath(pathT);
        } else {
            // ensure gps polyline cleared when no T points
            if (polylineGps) {
                polylineGps.setPath([]);
            }
        }

        // 2) Add directional arrow markers for consecutive T-points (Arrows)
        try {
            for (let i = 0; i < pathT.length - 1; i++) {
                const from = pathT[i];
                const to = pathT[i + 1];
                let heading = 0;
                try {
                    heading = google.maps.geometry.spherical.computeHeading(from, to);
                } catch (ex) {
                    heading = 0;
                }

                const midLat = (from.lat() + to.lat()) / 2;
                const midLng = (from.lng() + to.lng()) / 2;
                const mid = new google.maps.LatLng(midLat, midLng);

                const arrowIcon = {
                    path: google.maps.SymbolPath.FORWARD_CLOSED_ARROW,
                    scale: 3,
                    fillColor: BLUE,
                    fillOpacity: 0.95,
                    strokeColor: BLUE,
                    strokeWeight: 1,
                    rotation: heading
                };

                const arrowMarker = new google.maps.Marker({
                    position: mid,
                    map: map,
                    icon: arrowIcon,
                    optimized: false,
                    zIndex: 150 // arrows below circles and triangles
                });

                arrowMarkers.push(arrowMarker);
            }
        } catch (ex) {
            console.warn("googleTracking.updateGpsMarkers: arrow marker creation failed", ex);
        }

        // 3) Create circle markers for Ty === 'T' (Circles)
        try {
            for (const info of pointInfos) {
                if (info.ty !== 'T') continue;

                const icon = {
                    path: google.maps.SymbolPath.CIRCLE,
                    scale: 5,
                    fillColor: '#333333',
                    fillOpacity: 1,
                    strokeColor: '#333333',
                    strokeWeight: 1
                };

                const marker = new google.maps.Marker({
                    position: info.pos,
                    map: map,
                    title: info.logText || (`Point ${info.idx + 1}`),
                    icon: icon,
                    zIndex: 200
                });

                // popup with LogDate (open on click)
                marker.addListener('click', () => {
                    try {
                        if (!infoWindow) infoWindow = new google.maps.InfoWindow();
                        infoWindow.close();
                        infoWindow.setContent(`<div style="font-size:0.9rem;padding:4px 6px;">${String(info.logText)}</div>`);
                        infoWindow.open(map, marker);
                    } catch (ex) {
                        console.warn("googleTracking.updateGpsMarkers: infoWindow open failed", ex);
                    }
                });

                markers.push(marker);
            }
        } catch (ex) {
            console.warn("googleTracking.updateGpsMarkers: circle marker creation failed", ex);
        }

        // 4) Create triangle markers for Ty === 'P' (Triangles) — drawn last so they appear above circles/arrows
        try {
            for (const info of pointInfos) {
                if (info.ty !== 'P') continue;

                const triColor = triangleColorFromLog(info.logText);

                const triangleIcon = {
                    // small triangle; scale tuned so the marker is visually comparable to the circles
                    path: "M 0 -2 L 2 2 L -2 2 Z",
                    scale: 5,
                    fillOpacity: 1,
                    fillColor: triColor,
                    strokeWeight: 0
                };

                const marker = new google.maps.Marker({
                    position: info.pos,
                    map: map,
                    title: info.logText || (`Point ${info.idx + 1}`),
                    icon: triangleIcon,
                    zIndex: 300
                });

                marker.addListener('click', () => {
                    try {
                        if (!infoWindow) infoWindow = new google.maps.InfoWindow();
                        infoWindow.close();
                        infoWindow.setContent(`<div style="font-size:0.9rem;padding:4px 6px;">${String(info.logText)}</div>`);
                        infoWindow.open(map, marker);
                    } catch (ex) {
                        console.warn("googleTracking.updateGpsMarkers: infoWindow open failed", ex);
                    }
                });

                markers.push(marker);
            }
        } catch (ex) {
            console.warn("googleTracking.updateGpsMarkers: triangle marker creation failed", ex);
        }

        // adjust map view
        if (allLatLngs.length === 1) {
            map.setCenter(allLatLngs[0]);
            map.setZoom(15);
        } else if (allLatLngs.length > 1) {
            try {
                map.fitBounds(bounds);
            } catch (ex) {
                console.error("googleTracking.updateGpsMarkers: fitBounds failed", ex);
            }
        }
    }

    // Create the helper object for this script
    const helper = {
        initMap: function (elementId) {
            ensure(() => doInit(elementId));
        },
        updateMarkers: function (points) {
            ensure(() => doUpdate(points));
        },
        clearMarkers: function () {
            ensure(() => doClear());
        },
        // New: update GPS points with Ty and Log (shows popups, draws blue polyline for Ty='T' and arrows)
        updateGpsMarkers: function (points) {
            ensure(() => doUpdateGps(points));
        }
    };

    // If an existing global exists, preserve its properties and add/override the methods we need.
    if (existing && typeof existing === "object") {
        // copy any existing enumerable properties to a new object, then set our methods
        const merged = Object.assign({}, existing, helper);
        window.googleTracking = merged;
    } else {
        // No existing global — set our helper.
        window.googleTracking = helper;
    }

    // Make sure updateGpsMarkers is always present on the global object (avoids race / cached-old-file issues)
    // This assigns a stable function that will enqueue doUpdateGps via ensure(...) if the rest of the script
    // hasn't finished initialization yet.
    try {
        window.googleTracking = window.googleTracking || {};
        if (typeof window.googleTracking.updateGpsMarkers !== 'function') {
            // helper is defined above in this file and contains updateGpsMarkers, use it if available
            if (typeof helper !== 'undefined' && typeof helper.updateGpsMarkers === 'function') {
                window.googleTracking.updateGpsMarkers = helper.updateGpsMarkers;
            } else {
                // fallback: provide a function that will enqueue the work until doUpdateGps is available
                window.googleTracking.updateGpsMarkers = function (points) {
                    ensure(function () { doUpdateGps(points); });
                };
            }
        }
    } catch (ex) {
        console.warn("googleTracking: failed to ensure updateGpsMarkers on window.googleTracking", ex);
    }

    // existing diagnostics
    if (existing) {
        console.info("googleTracking: existing global detected, helper functions ensured/merged.");
    } else {
        console.info("googleTracking: helper installed.");
    }
})();