const ctx = document.getElementById("kargoChart").getContext("2d");

const kargoChart = new Chart(ctx, {
    type: 'line',
    data: {
        labels: ["Pzt", "Salý", "Çar", "Per", "Cum", "Cmt", "Paz"],
        datasets: [{
            label: "Teslim Edilen Kargo",
            data: [5, 12, 8, 10, 15, 7, 14],
            backgroundColor: "rgba(78, 115, 223, 0.1)",
            borderColor: "rgba(78, 115, 223, 1)",
            borderWidth: 2,
            pointBackgroundColor: "rgba(78, 115, 223, 1)",
            pointRadius: 4,
            tension: 0.3,
            fill: true
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: {
            x: {
                grid: {
                    display: false
                }
            },
            y: {
                beginAtZero: true
            }
        },
        plugins: {
            legend: {
                display: true
            },
            tooltip: {
                enabled: true
            }
        }
    }
});