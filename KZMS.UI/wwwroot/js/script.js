let time = document.querySelector(".uil-clock-three");



const foo = setInterval(() => {
    let date = new Date()
    time.style.fontStyle = "Plus Jakarta Sans, sans-serif"
    time.innerHTML = " " + date.getHours() + ":" + date.getMinutes() //+ ":" + date.getSeconds()//
}, 1000)

if (5 > 10) {
    clearInterval(foo);
}
