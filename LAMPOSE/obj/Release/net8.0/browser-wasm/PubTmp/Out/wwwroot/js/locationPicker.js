// =========================
// GLOBAL VARIABLES
// =========================

var locationMap = null;

var marker = null;

var dotnetRef = null;

// =========================
// GOOGLE MAP READY CHECK
// =========================

window.isGoogleMapsReady = function () {

    return typeof google !== "undefined"
        &&
        typeof google.maps !== "undefined";
};

// =========================
// LOCATION PICKER MAP
// =========================

window.initLocationMap = function (dotnetHelper) {

    try {

        dotnetRef = dotnetHelper;

        var mapDiv =
            document.getElementById("map");

        if (!mapDiv) {

            console.log("MAP DIV NOT FOUND");

            return;
        }

        // REMOVE OLD MAP
        if (locationMap) {

            locationMap.off();

            locationMap.remove();

            locationMap = null;
        }

        mapDiv.innerHTML = "";

        // CREATE LEAFLET MAP
        locationMap =
            L.map('map', {
                zoomControl: false
            }).setView(
                [17.7215, 83.3066],
                15
            );

        // TILE LAYER
        L.tileLayer(
            'https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',
            {
                attribution:
                    '© OpenStreetMap'
            }
        ).addTo(locationMap);

        // CLICK EVENT
        locationMap.on(
            'click',
            function (e) {

                setMarker(
                    e.latlng.lat,
                    e.latlng.lng
                );

                reverseGeocode(
                    e.latlng.lat,
                    e.latlng.lng
                );
            });

        // FIX SIZE ISSUE
        setTimeout(() => {

            if (locationMap) {

                locationMap.invalidateSize();
            }

        }, 1000);

        // GOOGLE SEARCH
        initializeGoogleSearch();

        console.log("Leaflet Map Initialized");

    }
    catch (e) {

        console.log(
            "initLocationMap ERROR",
            e
        );
    }
};

// =========================
// GOOGLE SEARCH
// =========================

function initializeGoogleSearch() {

    try {

        if (!window.isGoogleMapsReady()) {

            console.log("Google Maps not ready");

            return;
        }

        const input =
            document.getElementById("searchInput");

        if (!input) {

            return;
        }

        const autocomplete =
            new google.maps.places.Autocomplete(
                input,
                {
                    componentRestrictions: {
                        country: "in"
                    },

                    fields: [
                        "formatted_address",
                        "geometry",
                        "name"
                    ]
                }
            );

        autocomplete.addListener(
            "place_changed",
            function () {

                const place =
                    autocomplete.getPlace();

                if (
                    !place.geometry ||
                    !place.geometry.location
                ) {
                    return;
                }

                const lat =
                    place.geometry.location.lat();

                const lng =
                    place.geometry.location.lng();

                setMarker(lat, lng);

                reverseGeocode(lat, lng);
            });
    }
    catch (e) {

        console.log(
            "Google Search ERROR",
            e
        );
    }
}

// =========================
// SET MARKER
// =========================

function setMarker(lat, lng) {

    try {

        if (!locationMap) {
            return;
        }

        if (marker) {

            marker.setLatLng([lat, lng]);

        }
        else {

            marker =
                L.marker(
                    [lat, lng],
                    {
                        draggable: true
                    }
                ).addTo(locationMap);

            marker.on(
                'dragend',
                function () {

                    var pos =
                        marker.getLatLng();

                    reverseGeocode(
                        pos.lat,
                        pos.lng
                    );
                });
        }

        locationMap.setView(
            [lat, lng],
            16
        );
    }
    catch (e) {

        console.log(
            "setMarker ERROR",
            e
        );
    }
}

// =========================
// REVERSE GEOCODE
// =========================

window.reverseGeocode = function (lat, lng) {

    fetch(
        `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}&addressdetails=1`
    )
        .then(res => res.json())
        .then(data => {

            var a = data.address || {};

            var address =
                data.display_name || "";

            var landmark =
                a.road ||
                a.building ||
                a.shop ||
                "";

            var area =
                a.suburb ||
                a.city_district ||
                a.neighbourhood ||
                a.residential ||
                a.quarter ||
                a.borough ||
                a.village ||
                a.town ||
                "";

            // FALLBACK
            if (!area && address) {

                let parts =
                    address.split(",");

                for (let i = 0; i < parts.length; i++) {

                    let p =
                        parts[i].trim();

                    if (
                        p.length > 3 &&
                        !p.match(/\d/)
                    ) {

                        area = p;

                        break;
                    }
                }
            }

            var city =
                a.city ||
                a.state_district ||
                a.town ||
                a.county ||
                "Visakhapatnam";

            var pincode =
                a.postcode || "";

            if (dotnetRef) {

                dotnetRef.invokeMethodAsync(
                    "ReceiveLocation",
                    lat,
                    lng,
                    address,
                    landmark,
                    area,
                    city,
                    pincode
                );
            }
        })
        .catch(error => {

            console.log(
                "reverseGeocode ERROR",
                error
            );
        });
};

// =========================
// CURRENT LOCATION
// =========================

window.getCurrentLocation = function () {

    try {

        if (!navigator.geolocation) {

            console.log(
                "Geolocation not supported"
            );

            return;
        }

        navigator.geolocation.getCurrentPosition(

            function (pos) {

                var lat =
                    pos.coords.latitude;

                var lng =
                    pos.coords.longitude;

                setMarker(lat, lng);

                reverseGeocode(lat, lng);
            },

            function (error) {

                console.log(
                    "getCurrentLocation ERROR",
                    error
                );
            },

            {
                enableHighAccuracy: true,
                timeout: 15000,
                maximumAge: 0
            }
        );
    }
    catch (e) {

        console.log(
            "getCurrentLocation EXCEPTION",
            e
        );
    }
};

// =========================
// STORE USER LOCATION
// =========================

//window.getAndStoreCurrentLocation = function () {

//    return new Promise((resolve, reject) => {

//        try {

//            if (!navigator.geolocation) {

//                reject(
//                    "Geolocation not supported"
//                );

//                return;
//            }

//            navigator.geolocation.getCurrentPosition(

//                function (position) {

//                    const latitude =
//                        position.coords.latitude;

//                    const longitude =
//                        position.coords.longitude;

//                    localStorage.setItem(
//                        "Lampose_User_Latitude",
//                        latitude
//                    );

//                    localStorage.setItem(
//                        "Lampose_User_Longitude",
//                        longitude
//                    );

//                    console.log(
//                        "LAT:",
//                        latitude
//                    );

//                    console.log(
//                        "LNG:",
//                        longitude
//                    );

//                    resolve({
//                        latitude: latitude,
//                        longitude: longitude
//                    });
//                },

//                function (error) {

//                    console.log(
//                        "LOCATION ERROR",
//                        error
//                    );

//                    reject(error);
//                },

//                {
//                    enableHighAccuracy: true,
//                    timeout: 15000,
//                    maximumAge: 0
//                }
//            );
//        }
//        catch (e) {

//            console.log(
//                "getAndStoreCurrentLocation ERROR",
//                e
//            );

//            reject(e);
//        }
//    });
//};



window.getAndStoreCurrentLocation = function () {

    return new Promise((resolve, reject) => {

        try {

            // CHECK GEOLOCATION SUPPORT
            if (!navigator.geolocation) {

                console.log(
                    "Geolocation NOT Supported"
                );

                reject(
                    "Geolocation NOT Supported"
                );

                return;
            }

            navigator.geolocation.getCurrentPosition(

                function (position) {

                    try {

                        const latitude =
                            position.coords.latitude;

                        const longitude =
                            position.coords.longitude;

                        // SAVE IN LOCAL STORAGE
                        localStorage.setItem(
                            "Lampose_User_Latitude",
                            latitude
                        );

                        localStorage.setItem(
                            "Lampose_User_Longitude",
                            longitude
                        );

                        console.log(
                            "LOCATION SUCCESS"
                        );

                        console.log(
                            "LAT:",
                            latitude
                        );

                        console.log(
                            "LNG:",
                            longitude
                        );

                        resolve({
                            latitude: latitude,
                            longitude: longitude
                        });
                    }
                    catch (e) {

                        console.log(
                            "SAVE LOCATION ERROR",
                            e
                        );

                        reject(e);
                    }
                },

                function (error) {

                    console.log(
                        "LOCATION ERROR"
                    );

                    console.log(error);

                    reject(error);
                },

                {
                    enableHighAccuracy: true,
                    timeout: 15000,
                    maximumAge: 0
                }
            );
        }
        catch (e) {

            console.log(
                "getAndStoreCurrentLocation ERROR",
                e
            );

            reject(e);
        }
    });
};


// =========================
// TRACKING VARIABLES
// =========================

window.trackingMap = null;

window.riderMarker = null;

window.userMarker = null;

window.restaurantMarker = null;

window.directionsService = null;

window.directionsRenderer = null;

// =========================
// INITIALIZE TRACKING MAP
// =========================

window.initializeTrackingMap = function (
    restaurantLat,
    restaurantLng,
    userLat,
    userLng
) {

    try {

        if (!window.isGoogleMapsReady()) {

            console.log(
                "Google Maps not loaded"
            );

            return;
        }

        restaurantLat =
            parseFloat(restaurantLat);

        restaurantLng =
            parseFloat(restaurantLng);

        userLat =
            parseFloat(userLat);

        userLng =
            parseFloat(userLng);

        const mapDiv =
            document.getElementById("map");

        if (!mapDiv) {

            console.log(
                "TRACK MAP DIV NOT FOUND"
            );

            return;
        }

        mapDiv.innerHTML = "";

        window.trackingMap =
            new google.maps.Map(
                mapDiv,
                {
                    zoom: 15,

                    center: {
                        lat: restaurantLat,
                        lng: restaurantLng
                    },

                    mapTypeId: "roadmap",

                    streetViewControl: false,

                    fullscreenControl: false,

                    mapTypeControl: false
                });

        window.directionsService =
            new google.maps.DirectionsService();

        window.directionsRenderer =
            new google.maps.DirectionsRenderer({

                suppressMarkers: true,

                polylineOptions: {

                    strokeColor: "#16a34a",

                    strokeWeight: 6
                }
            });

        window.directionsRenderer.setMap(
            window.trackingMap
        );

        // RESTAURANT MARKER
        window.restaurantMarker =
            new google.maps.Marker({

                position: {
                    lat: restaurantLat,
                    lng: restaurantLng
                },

                map: window.trackingMap,

                title: "Restaurant",

                icon: {
                    url:
                        "https://maps.google.com/mapfiles/ms/icons/red-dot.png"
                }
            });

        // USER MARKER
        window.userMarker =
            new google.maps.Marker({

                position: {
                    lat: userLat,
                    lng: userLng
                },

                map: window.trackingMap,

                title: "Customer",

                icon: {
                    url:
                        "https://maps.google.com/mapfiles/ms/icons/green-dot.png"
                }
            });

        const bounds =
            new google.maps.LatLngBounds();

        bounds.extend({
            lat: restaurantLat,
            lng: restaurantLng
        });

        bounds.extend({
            lat: userLat,
            lng: userLng
        });

        window.trackingMap.fitBounds(bounds);

        console.log(
            "Tracking Map Initialized"
        );
    }
    catch (e) {

        console.log(
            "initializeTrackingMap ERROR",
            e
        );
    }
};

// =========================
// UPDATE RIDER
// =========================

window.updateRiderMarker = function (
    riderLat,
    riderLng,
    restaurantLat,
    restaurantLng,
    userLat,
    userLng
) {

    try {

        if (!window.trackingMap) {

            console.log(
                "Tracking Map not ready"
            );

            return;
        }

        riderLat =
            parseFloat(riderLat);

        riderLng =
            parseFloat(riderLng);

        if (!window.riderMarker) {

            window.riderMarker =
                new google.maps.Marker({

                    position: {
                        lat: riderLat,
                        lng: riderLng
                    },

                    map: window.trackingMap,

                    title: "Rider",

                    optimized: false,

                    icon: {
                        url:
                            "https://img.icons8.com/color/96/deliveryman.png",

                        scaledSize:
                            new google.maps.Size(
                                50,
                                50
                            )
                    }
                });

        }
        else {

            window.riderMarker.setPosition({

                lat: riderLat,
                lng: riderLng
            });
        }

        drawRoute(
            riderLat,
            riderLng,
            userLat,
            userLng
        );
    }
    catch (e) {

        console.log(
            "updateRiderMarker ERROR",
            e
        );
    }
};

// =========================
// DRAW ROUTE
// =========================

function drawRoute(
    riderLat,
    riderLng,
    userLat,
    userLng
) {

    try {

        if (
            !window.directionsService ||
            !window.directionsRenderer
        ) {

            return;
        }

        const request = {

            origin: {
                lat: parseFloat(riderLat),
                lng: parseFloat(riderLng)
            },

            destination: {
                lat: parseFloat(userLat),
                lng: parseFloat(userLng)
            },

            travelMode:
                google.maps.TravelMode.DRIVING
        };

        window.directionsService.route(

            request,

            function (result, status) {

                if (status === "OK") {

                    window.directionsRenderer
                        .setDirections(result);

                    const leg =
                        result.routes[0].legs[0];

                    const eta =
                        leg.duration.text;

                    const etaElement =
                        document.getElementById(
                            "etaText"
                        );

                    if (etaElement) {

                        etaElement.innerHTML =
                            eta;
                    }
                }
                else {

                    console.log(
                        "ROUTE ERROR",
                        status
                    );
                }
            });
    }
    catch (e) {

        console.log(
            "drawRoute ERROR",
            e
        );
    }
}

console.log(
    "locationPicker.js loaded successfully"
);