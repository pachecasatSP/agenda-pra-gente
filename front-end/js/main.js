
function getProfileInfo() {
    var info = sessionStorage.getItem("profileInfo");
    if (info === null)
        location.href = '/index.html';

    return JSON.parse(info);
}

function setUserInfo() {
    const profileInfo = getProfileInfo();
    $("#user-info").text(`${profileInfo.name} ${profileInfo.email}`);
}

const onboardCustomer = (code, action) => {
    const waba_details = JSON.parse(sessionStorage.getItem("waba_details"));
    const data = {
        code: code,
        phoneNumberId: waba_details.data.phone_number_id
    };

    
    $.ajax({
        type: "POST",
        url: "https://localhost:7192/api/profile/onboarding",
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        success: (data) => {
            action(data);
        },
        error: (err) => {
            console.log(err);
        }
    });
}

const showAlert = (level, msg) => {
    switch (level) {
        case "success":
            $(".toast").addClass('bg-success');
            break;
        case "warning":
            $(".toast").addClass('bg-warning');
            break;
        case "danger":
            $(".toast").addClass('bg-danger');
            break;
        default:
            break;
    }

    $(".toast-body").html(msg);
    $(".toast").toast('show');
}

const copy = (value) => {
    navigator.clipboard.writeText(value);
}

const getProfileByEmail = (email, action) => {
    $.ajax({
        type: "GET",
        url: `https://localhost:7192/api/profile/email/${email}`,
        contentType: "application/json; charset=utf-8",
        success: (data) => {
            action(data);
        },
        error: (err) => {
            console.log(err);
        }
    });
}

const saveProfile = (profileData) => {
    $.ajax({
        type: "POST",
        url: `https://localhost:7192/api/profile`,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(profileData),
        success: (data) => {
            return data;
        },
        error: (err) => {
            console.log(err);
        }
    });
}

const handleImage = async (file) => {
    const valid = ['jpg', 'jpeg', 'png', 'gif'];
    const extensaoArquivo = file.name.split('.').pop().toLowerCase();

    if (!extensoesValidas.includes(extensaoArquivo)) {
        alert("Por favor, selecione uma imagem válida (jpg, jpeg, png, gif).");
        return;
    }

    const token = sessionStorage.getItem("authToken");
    const phoneNumberId = JSON.parse(sessionStorage.getItem('waba_details')).data.phone_number_id;

    const formData = new FormData();
    formData.append('file', file);
    formData.append('messaging_product', 'whatsapp');

    try {
        // Envio da imagem para a API do WhatsApp Business
        const response = await fetch(`https://graph.facebook.com/v21.0/${phoneNumberId}/media`, {
            method: 'POST',
            headers: {
                'Authorization': `Bearer ${token}`
            },
            body: formData
        });

        // Tratamento da resposta
        const data = await response.json();
        if (response.ok && data.id) {
            var waba_details = JSON.parse(sessionStorage.getItem('waba_details'));
            waba_details.data.greetingImageId = data.id;

            var reader = new FileReader();

            reader.onload = function (e) {
                $('#imgGreeting').attr('src', e.target.result).width(100).height(100);
            };

            reader.readAsDataURL(file);

        } else {
            alert(`Erro ao enviar imagem: ${data.error.message || 'Erro desconhecido'}`);
        }
    } catch (error) {
        resultado.textContent = `Erro na requisição: ${error.message}`;
    }

}
const sendVerificationCode = async (phone) => {
    $.ajax({
        type: "POST",
        url: `https://localhost:7192/api/profile/verifynumber/${phone}`,
        contentType: "application/json; charset=utf-8",
        success: (data) => {
           
        },
        error: (err) => {
            console.log(err);
        }
    });
}

const validateCode = async (data,action) => {
    $.ajax({
        type: "POST",
        url: `https://localhost:7192/api/profile/validatecode`,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(data),
        success: (data) => {
            action(data);
        },
        error: (err) => {
            console.log(err);
        }
    });
}

const get_mask = (input_value) => {
    // Remove caracteres não numéricos
    var numbers = input_value.replace(/\D+/g, '');
    return numbers.length <= 11 ? '000.000.000-000' : '00.000.000/0000-00';
}
