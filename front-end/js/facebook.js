
window.fbAsyncInit = function () {
    FB.init({
        appId: "878639773766362",
        autoLogAppEvents: true,
        xfbml: true,
        version: "v22.0",
    });
};

function statusChangeCallback(response) {
    if (response.status === "connected") {
        FB.api("/me", { fields: "id,email,name,picture" }, function (response) {
            const user = {
                name: response.name,
                email: response.email
            };

            sessionStorage.setItem('profileInfo', JSON.stringify(user));
            location.href='/home.html';
        });
    } else {
        document.getElementById("status").innerHTML =
            "Ocorreu um erro ao realizar o login.";
    }
}

function checkLoginState(callback) {
    FB.getLoginStatus(function (response) {
        statusChangeCallback(response, callback);
    });
}

function logout() {
    FB.logout(function (response) {
        location.href="/index.html"
        sessionStorage.clear();
    });
}
