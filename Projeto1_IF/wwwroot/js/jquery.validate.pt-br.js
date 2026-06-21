/*
Aluno: Erick Bento Dias Ferreira
Disciplina: Programação Web II
*/

jQuery.extend(jQuery.validator.messages, {
    required: "Este campo é obrigatório.",
    email: "Por favor, informe um e-mail válido.",
    number: "Por favor, informe um número válido.",
    digits: "Por favor, informe apenas números.",
    minlength: jQuery.validator.format(
        "Informe pelo menos {0} caracteres."
    ),
    maxlength: jQuery.validator.format(
        "Informe no máximo {0} caracteres."
    )
});