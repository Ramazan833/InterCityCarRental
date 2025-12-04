let map;
let routeControl;

window.onload = function () {
    // Центр Актау
    map = L.map('map').setView([43.6532, 51.1722], 10);

    // OpenStreetMap (без ключа!)
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19
    }).addTo(map);
};

// Построение маршрута
function buildRoute() {
    const from = document.getElementById("from").value;
    const to = document.getElementById("to").value;

    if (!from || !to) {
        alert("Введите откуда и куда!");
        return;
    }

    if (routeControl) {
        map.removeControl(routeControl);
    }

    // Построение маршрута через бесплатный сервис OSRM
    routeControl = L.Routing.control({
        waypoints: [
            L.Routing.waypoint(null, from),
            L.Routing.waypoint(null, to)
        ],
        router: L.Routing.osrmv1({
            serviceUrl: "https://router.project-osrm.org/route/v1"
        }),
        lineOptions: {
            styles: [{ color: '#0078d7', weight: 5 }]
        }
    }).addTo(map);

    // Показ рекомендаций по авто
    showCar();
}

// Показ случайного автомобиля
function showCar() {
    const cars = [
        { name: "Toyota Camry", desc: "Комфортный седан.", price: "18 000 ₸ / день", img: "/images/cars/toyota.jpg" },
        { name: "Hyundai Tucson", desc: "Удобный кроссовер.", price: "20 000 ₸ / день", img: "/images/cars/hunday.jpg" },
        { name: "BMW M5", desc: "Премиум-класс.", price: "25 000 ₸ / день", img: "/images/cars/bmw.jpg" }
    ];

    const car = cars[Math.floor(Math.random() * cars.length)];

    document.getElementById("carImage").src = car.img;
    document.getElementById("carName").innerText = car.name;
    document.getElementById("carDesc").innerText = car.desc;
    document.getElementById("carPrice").innerText = car.price;

    document.getElementById("carRecommendation").classList.remove("d-none");
}
