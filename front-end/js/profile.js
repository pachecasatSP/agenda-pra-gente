let flowResultData;
window.fbAsyncInit = function () {
    FB.init({
        appId: "1239853520504171",
        autoLogAppEvents: true,
        xfbml: true,
        version: "v21.0",
    });
};

window.addEventListener('message', (event) => {
    if (event.origin !== "https://www.facebook.com") return;

    flowResultData = JSON.parse(event.data);
    if (flowResultData.event === "FINISH") {
        sessionStorage.setItem('waba_details', JSON.stringify(flowResultData));
        tryFillWabaDetails();
    }
    else if (flowResultData.event === "CANCEL")
        showAlert('danger', 'Você precisa completar o fluxo para <br/>conectar o seu negócio ao AgendaPRAgente!<br/> Siga os passos até o final e clique em concluir.')

});

let loginOptions;
const launchWhatsAppSignup = () => {
    const data = JSON.parse(sessionStorage.getItem("personalData"));
    loginOptions = setLoginOptions(data);

    FB.login(fbLoginCallback, loginOptions);
}

const fbLoginCallback = (response) => {
    if (response.authResponse) {
        const code = response.authResponse.code;
        if (code) {
            $("#code").text(code);
            if (flowResultData.event === 'FINISH') {
                const token = onboardCustomer(code, (data) => {
                    sessionStorage.setItem("authToken", data.token);
                });
            }
        }
    }
}

$("#formFile").on('change', (e) => {
    var file = e.target.files[0];
    handleImage(file);
})
$("#nomeEmpresa").on('blur', () => {
    $("#waConta").val($("#nomeEmpresa").val());
    $("#nomeExibicao").val($("#nomeEmpresa").val());
});

$("#back-waba").on('click', () => {
    sessionStorage.removeItem('waba_details');
    $(".nav-tabs button[data-bs-target='#dados-cadastrais']").tab('show');
})

$('button[data-bs-toggle="tab"]').on('shown.bs.tab', (e) => {
    if (e.target.id === 'waba-tab')
        tryFillWabaDetails();
});


const changeVerifiyGroupState = () => {
    $("#telefoneContato").attr('disabled', 'disabled');
    $("#verify-status").removeClass('fa-eye btn btn-outline-dark')
        .addClass('fa-check btn btn-success');
    $("#verify-status").attr('title', 'Verificado');
    $("#statusContato").val('VERIFIED');
    $("#btn-validate-code").attr('disabled', 'disabled');
}


$(document).ready(function () {
    setUserInfo();
    tryFillForm();

    $('[data-toggle="tooltip"]').tooltip({
        placement: 'top'
    });

    const userData = getProfileInfo();
    $("#email").val(userData.email);
    $("#nome").val(userData.name);

    $('#documento').mask(get_mask, {
        onKeyPress: function (input_value, event, element, options) {
            element.mask(get_mask, options);
        }
    });

    $('#telefone').mask('(00) 00000-0000');
    $('#telefoneContato').mask('(00) 00000-0000');

    $("#verify-status").on('click', () => {
        const tel = $("#telefoneContato").val();
        if (tel === '')
            return;

        const phone = tel.replace('(', '').replace(")", "").replace(" ", "").replace("-", "");

        const code = sendVerificationCode(phone)
        $("#verify-tel-number").html(`<strong>${tel}</strong>`);
        $("#verifyModal").modal('show');

    });

    $("#confirm-payment").on('click', () =>{
        $("#confirmModal").modal('show');
    });

    $("#btn-validate-code").on('click', () => {
        var data = {
            code: $("#verify-code").val(),
            telephone: $("#telefoneContato").val().replace('(', '').replace(")", "").replace(" ", "").replace("-", "")
        }

        validateCode(data, (response) => {
            if (!response) {
                alert('Código de validação inválido. Tente novamente.');
                return;
            }
            $("#verifyModal").modal('hide');
            changeVerifiyGroupState();
        });
    })

    $("#save-waba-details").on('click', (e) => {
        const profileData = JSON.parse(sessionStorage.getItem('personalData'));
        const waba_details = JSON.parse(sessionStorage.getItem("waba_details"));
        const data = {
            name: profileData.name,
            email: profileData.email,
            telephone: profileData.telephone,
            address: {
                street: profileData.address.street,
                district: profileData.address.district,
                city: profileData.address.city,
                state: profileData.address.state,
            },
            waba_name: profileData.waba_name,
            business_name: profileData.business_name,
            displayName: profileData.displayName,
            category: profileData.category,
            about: profileData.about,
            website: profileData.website,
            wabadetails: {
                phone_Number_Id: waba_details.data.phone_number_id,
                waba_id: waba_details.data.waba_id,
                greetingImageId: '123456666777',
                greetingCustomMessage: $("#greetingMessage").val()
            },
            contactNumber: $("#telefoneContato").val(),
            contactStatus: $("#statusContato").val(),
            documentNumber: $("#documento").val()
        };

        const entity = saveProfile(data);
        e.preventDefault();
    });

    $("#save-personal-data").on('click', (e) => {
        if($("#statusContato").val() !== "VERIFIED")
        {
            alert('Por favor, realize a verificação do número de contato.');
            return;
        }

        const data = {
            name: $("#nome").val(),
            email: $("#email").val(),
            telephone: $("#telefone").val().replace('(', '').replace(' ', '').replace(')', '').replace('-', ''),
            address: {
                street: $("#rua").val(),
                district: $("#bairro").val(),
                city: $("#cidade").val(),
                state: $("#estado").val(),
            },
            waba_name: $("#waConta").val(),
            business_name: $("#nomeEmpresa").val(),
            displayName: $("#nomeExibicao").val(),
            category: $("#categoria").val(),
            about: $("#sobre").val(),
            website: $("#site").val(),
            contactPhone: {
                number: $("#telefoneConteto").val(),
                status: $("#statusContato").val()
            }
        };

        sessionStorage.setItem('personalData', JSON.stringify(data));

        tryFillWabaDetails();
        showAlert('success', 'Dados salvos com sucesso.');
        $(".nav-tabs button[data-bs-target='#waba']").tab('show');
        e.preventDefault();
    });

    // Validação do formulário usando o jQuery Validation Plugin
    $("#formularioDadosBasicos").validate({
        rules: {
            email: {
                required: true,
                email: true
            },
            nome: {
                required: true,
                minlength: 3
            },
            nomeEmpresa: {
                required: true
            },
            telefone: {
                required: true,
                minlength: 15,
                maxlength: 15
            },
            rua: {
                required: true
            },
            cidade: {
                required: true
            },
            bairro: {
                required: true
            },
            estado: {
                required: true
            },
            site: {
                required: true,
                url: true
            },
            categoria: {
                required: true
            },
            waConta: {
                required: true
            },
            nomeExibicao: {
                required: true
            },
            sobre: {
                required: true
            }
        },
        messages: {
            email: {
                required: "Por favor, insira um e-mail.",
                email: "Por favor, insira um e-mail válido."
            },
            nome: {
                required: "Por favor, insira seu nome.",
                minlength: "O nome deve ter pelo menos 3 caracteres."
            },
            nomeEmpresa: {
                required: "Por favor, insira o nome da empresa."
            },
            telefone: {
                required: "Por favor, insira seu número de telefone.",
                digits: "O telefone deve conter apenas números.",
                minlength: "O telefone deve ter no mínimo 10 dígitos.",
                maxlength: "O telefone deve ter no máximo 14 dígitos."
            },
            rua: "Por favor, insira a rua.",
            cidade: "Por favor, insira a cidade.",
            bairro: "Por favor, insira o bairro.",
            estado: "Por favor, selecione um estado.",
            site: {
                required: "Por favor, insira o site.",
                url: "Por favor, insira uma URL válida."
            },
            categoria: "Por favor, selecione uma categoria.",
            waConta: "Por favor, insira o nome da conta do WhatsApp Business.",
            nomeExibicao: "Por favor, insira o nome de exibição.",
            sobre: "Por favor, insira uma descrição sobre você ou sua empresa."
        },
        errorClass: "text-danger",
        errorElement: "small",
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        }
    });
});

const tryFillForm = () => {
    const profileInfo = getProfileInfo();

    getProfileByEmail(profileInfo.email, (personalData) => {
        $("#nome").val(profileInfo.name);
        $("#email").val(profileInfo.email);
        $("#telefone").val(personalData.waba_Telephone);
        $("#rua").val(personalData.address.street);
        $("#bairro").val(personalData.address.district);
        $("#cidade").val(personalData.address.city);
        $("#estado").val(personalData.address.state);
        $("#waConta").val(personalData.waba_Name);
        $("#nomeEmpresa").val(personalData.business_name);
        $("#nomeExibicao").val(personalData.displayName);
        $("#categoria").val(personalData.category);
        $("#sobre").val(personalData.about);
        $("#site").val(personalData.website);
        $("#telefoneContato").val(personalData.contactPhone.numnber);
        $("#documento").val(personalData.documentNumber);

        if (personalData.contactPhone.status === 'VERIFIED') {
            changeVerifiyGroupState();
        }

        const waba_details = { data: { phone_number_id: personalData.wabaDetails.phone_Number_Id, waba_id: personalData.wabaDetails.waba_Id } }
        $("#greetingMessage").val(personalData.wabaDetails.greetingCustomMessage);
        
        sessionStorage.setItem('waba_details', JSON.stringify(waba_details));
    });

}

const tryFillWabaDetails = () => {
    const waba_details = JSON.parse(sessionStorage.getItem("waba_details"));
    if (waba_details === null)
        return;

    $("#waba_id").val(waba_details.data.waba_id);
    $("#number_id").val(waba_details.data.phone_number_id);
    $("#connection-data").show();
    $(".btn-facebook.add").hide();
    $("#disclaimer-connect-waba").hide();
}

const setLoginOptions = (data) => {
    var options =
    {
        config_id: '986244349942597',
        response_type: 'code',
        override_default_response_type: true,
        extras: {
            setup: {
                business: {
                    name: data.business_name,
                    email: data.email,
                    phone: {
                        code: 55,
                        number: data.telephone
                    },
                    website: data.website,
                    address: {
                        streetAddress1: data.address.street,
                        city: data.address.city,
                        state: data.address.state,
                        country: 'BR'
                    }
                },
                phone: {
                    displayName: data.displayName,
                    category: data.category,
                    description: data.about
                },
            },
            featureType: '',
            sessionInfoVersion: '2'
        }
    };

    return options;
}
