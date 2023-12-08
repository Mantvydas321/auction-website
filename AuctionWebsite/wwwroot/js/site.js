// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function UpdateAuctionTime() {

    var now = new Date();

    const auctionTimeElements = document.getElementsByClassName("auction-time");
    for (var parentElement of auctionTimeElements)
    {
        var hiddenElement = parentElement.getElementsByClassName("hidden")[0];
        var displayElement = parentElement.getElementsByClassName("auction-counter")[0];

        var timestamp = Number(hiddenElement.innerHTML);
        var time = new Date(timestamp);
        var delta = now - time;
        if (delta > 0) {
            displayElement.innerHTML = 'Completed';
        }
        else
        {
            delta = Math.abs(delta);

            var days = Math.floor(delta / (1000 * 60 * 60 * 24));
            delta -= days * (1000 * 60 * 60 * 24);

            var hours = Math.floor(delta / (1000 * 60 * 60));
            delta -= hours * (1000 * 60 * 60);

            var mins = Math.floor(delta / (1000 * 60));
            delta -= mins * (1000 * 60);

            var seconds = Math.floor(delta / (1000));
            delta -= seconds * (1000);


            var formatedDate = "";

            if (days != 0 && days != 1) {
                formatedDate += days + ' Days ';
            }
            else if (days == 1) {
                formatedDate += days + ' Day ';
            }
            if (hours != 0 && hours != 1) {
                formatedDate += hours + ' Hours ';
            }
            else if (hours == 1) {
                formatedDate += hours + ' Hour ';
            }
            if (mins != 0 && mins != 1) {
                formatedDate += mins + ' Minutes ';
            }
            else if (mins == 1) {
                formatedDate += mins + ' Minute ';
            }
            if (seconds != 0 && seconds != 1) {
                formatedDate += seconds + ' Seconds';
            }
            else if (seconds == 1) {
                formatedDate += seconds + ' Second ';
            }
            displayElement.innerHTML = formatedDate;
        }

        console.log(time)
    }
    //var firstIMG = document.getElementById('mylink').getElementsByTagName('img')[0];
}
UpdateAuctionTime();
setInterval(UpdateAuctionTime, 1000);
