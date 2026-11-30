/* =========================================================
   Soru yönetimi – soru / seçenek ekleme, silme (AJAX)
   Liste sunucuda partial view olarak üretilip HTML olarak alınır.
   ========================================================= */
$(function () {
    const $page = $('#questionPage');
    const surveyId = $page.data('survey-id');
    const urls = {
        list: $page.data('url-list'),
        add: $page.data('url-add'),
        remove: $page.data('url-delete'),
        toggleRequired: $page.data('url-toggle-required'),
        addOption: $page.data('url-add-option'),
        deleteOption: $page.data('url-delete-option')
    };
    const $list = $('#questionList');

    function loadQuestions() {
        $.get(urls.list, { surveyId: surveyId }).done(html => $list.html(html));
    }

    // Soru tipi "Açık uçlu" ise seçenek alanını gizle
    $('input[name="qType"]').on('change', function () {
        $('#optionsGroup').toggle($(this).val() !== '3');
    });

    // ---- Soru ekle ----
    $('#questionForm').on('submit', function (e) {
        e.preventDefault();
        const text = $('#qText').val().trim();
        if (!text) {
            showToast('Soru metni boş olamaz.', 'warning');
            $('#qText').trigger('focus');
            return;
        }

        const $btn = $('#btnAddQuestion').prop('disabled', true);
        $.post(urls.add, {
            SurveyId: surveyId,
            Text: text,
            Type: $('input[name="qType"]:checked').val(),
            IsRequired: $('#qRequired').is(':checked'),
            OptionsText: $('#qOptions').val()
        }).done(function (res) {
            if (handleResult(res)) {
                $('#qText').val('');
                $('#qOptions').val('');
                loadQuestions();
            }
        }).always(() => $btn.prop('disabled', false));
    });

    // ---- Soru sil ----
    $list.on('click', '.js-delete-question', function () {
        const $card = $(this).closest('.question-card');
        if (!confirm('Bu soru ve verilen tüm cevapları silinecek. Devam edilsin mi?')) return;

        $.post(urls.remove, { id: $card.data('id') }).done(function (res) {
            if (handleResult(res)) $card.slideUp(200, loadQuestions);
        });
    });

    // ---- Zorunlu / isteğe bağlı ----
    $list.on('click', '.js-toggle-required', function () {
        const id = $(this).closest('.question-card').data('id');
        $.post(urls.toggleRequired, { id: id }).done(function (res) {
            if (handleResult(res)) loadQuestions();
        });
    });

    // ---- Seçenek ekle ----
    function addOption($card) {
        const $input = $card.find('.js-option-input');
        const text = $input.val().trim();
        if (!text) return;

        $.post(urls.addOption, { QuestionId: $card.data('id'), Text: text }).done(function (res) {
            if (handleResult(res)) loadQuestions();
        });
    }

    $list.on('click', '.js-add-option', function () {
        addOption($(this).closest('.question-card'));
    });

    $list.on('keydown', '.js-option-input', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            addOption($(this).closest('.question-card'));
        }
    });

    // ---- Seçenek sil ----
    $list.on('click', '.js-delete-option', function () {
        const $li = $(this).closest('li');
        $.post(urls.deleteOption, { id: $li.data('option-id') }).done(function (res) {
            if (handleResult(res)) $li.fadeOut(200, () => $li.remove());
        });
    });

    loadQuestions();
});
