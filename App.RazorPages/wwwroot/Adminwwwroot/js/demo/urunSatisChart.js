var ctx = document.getElementById("siparisChart");
var siparisChart = new Chart(ctx, {
    type: 'line',
    data: {
        labels: ["Pzt", "Sali", "Car", "Per", "Cum", "Cmt", "Paz"],
        datasets: [{
            label: "Siparis",
            data: [30, 45, 35, 50, 60, 40, 70],
            backgroundColor: "rgba(78, 115, 223, 0.05)",
            borderColor: "rgba(78, 115, 223, 1)",
            pointRadius: 3,
            pointBackgroundColor: "rgba(78, 115, 223, 1)",
            pointBorderColor: "rgba(78, 115, 223, 1)",
        }],
    },
    options: {
        maintainAspectRatio: false,
        scales: {
            xAxes: [{ gridLines: { display: false } }],
            yAxes: [{ ticks: { beginAtZero: true } }]
        }
    }
});
