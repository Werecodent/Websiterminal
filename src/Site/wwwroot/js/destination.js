/**
 * Populates 'goto {destination}' with the currently loading page.
 */
function setDestination() {
  var destination = location.pathname.substring(1);
  if (destination) {
    document.getElementById("destination").innerHTML = decodeURI(destination);
  } else {
    document.getElementById("destination").innerHTML = "home";
  }
}

setDestination();
