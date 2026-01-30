
    function filterData() {
        // Input value hasil karen
        let input = document.getElementById("userInput");
    let filter = input.value.toLowerCase();

    // --- Desktop Table Filter ---
    let table = document.querySelector(".table");
    let tr = table.getElementsByTagName("tr");

    for (let i = 1; i < tr.length; i++) { // i=1 kyunke 0 header hai
        let rowText = tr[i].textContent.toLowerCase();
    if (rowText.includes(filter)) {
        tr[i].style.display = "";
            } else {
        tr[i].style.display = "none";
            }
        }

    // --- Mobile Cards Filter ---
    let cards = document.getElementsByClassName("mobile-card");
    for (let i = 0; i < cards.length; i++) {
        let cardText = cards[i].textContent.toLowerCase();
    if (cardText.includes(filter)) {
        cards[i].style.display = "";
            } else {
        cards[i].style.display = "none";
            }
        }
    }
