/* Serie A Admin - admin.js
   Mobil menü, bildirim, pencere aç/kapat, takım formu doldurma + rozet önizleme. */
(function () {
    'use strict';

    const $ = (sel, root = document) => root.querySelector(sel);
    const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));

    /* ---------- Mobil menü ---------- */
    const toggleBtn = $('[data-sidebar-toggle]');
    function setSidebar(open) {
        document.body.classList.toggle('sidebar-open', open);
        toggleBtn?.setAttribute('aria-expanded', String(open));
    }
    toggleBtn?.addEventListener('click', () => setSidebar(!document.body.classList.contains('sidebar-open')));
    $$('[data-sidebar-close]').forEach((el) => el.addEventListener('click', () => setSidebar(false)));

    /* ---------- Bildirim: 3,5 saniye sonra kaybolur ---------- */
    $$('.toast-a').forEach((t) => setTimeout(() => t.remove(), 3500));

    /* ---------- Bütün pencereler: kapat butonu + hata varsa açık gel ---------- */
    $$('dialog').forEach((dlg) => {
        $$('[data-modal-close]', dlg).forEach((btn) => btn.addEventListener('click', () => dlg.close()));
        if (dlg.dataset.openOnLoad === 'true') dlg.showModal();
    });

    /* ---------- Takım penceresi ---------- */
    const teamModal = $('#team-modal');
    if (teamModal) {
        const form = $('form', teamModal);
        const field = (name) => form.elements[name];

        function updatePreview() {
            const crest = $('[data-preview-crest]', teamModal);
            crest.textContent = (field('ShortName').value || '---').toUpperCase();
            crest.style.setProperty('--crest-a', field('PrimaryColor').value);
            crest.style.setProperty('--crest-b', field('SecondaryColor').value);
            $('[data-preview-name]', teamModal).textContent = field('Name').value || 'Takım adı';
            $('[data-preview-meta]', teamModal).textContent =
                [field('City').value, field('Stadium').value].filter(Boolean).join(', ') || 'Şehir, stadyum';
            $('[data-color-a]', teamModal).textContent = field('PrimaryColor').value.toUpperCase();
            $('[data-color-b]', teamModal).textContent = field('SecondaryColor').value.toUpperCase();
        }

        function openTeamModal(values, isEdit) {
            // Önceki hatalı denemenin izlerini temizle
            $$('.has-error', form).forEach((el) => el.classList.remove('has-error'));
            $('[data-form-alert]', form).classList.remove('is-visible');

            Object.entries(values).forEach(([name, value]) => { field(name).value = value; });
            form.action = isEdit ? form.dataset.editAction : form.dataset.createAction;
            $('#team-modal-title').textContent = isEdit ? 'Takımı Düzenle' : 'Yeni Takım Ekle';
            updatePreview();
            teamModal.showModal();
        }

        $('[data-open-create]')?.addEventListener('click', () => openTeamModal({
            Id: '', Name: '', ShortName: '', City: '', Stadium: '', LogoUrl: '',
            PrimaryColor: '#1E5BD8', SecondaryColor: '#FFFFFF'
        }, false));

        $$('[data-edit]').forEach((btn) => btn.addEventListener('click', () => {
            const d = btn.closest('tr').dataset;   // _TeamRow'daki data-... değerleri
            openTeamModal({
                Id: d.id, Name: d.name, ShortName: d.shortName, City: d.city, Stadium: d.stadium,
                LogoUrl: d.logoUrl || '', PrimaryColor: d.primaryColor, SecondaryColor: d.secondaryColor
            }, true);
        }));

        form.addEventListener('input', updatePreview);
        updatePreview();
    }

    /* ---------- Silme onayı (takım ve maç için ortak) ---------- */
    const deleteModal = $('#delete-modal');
    if (deleteModal) {
        const form = $('form', deleteModal);
        $$('[data-delete]').forEach((btn) => btn.addEventListener('click', () => {
            form.action = btn.dataset.delete;
            $('#delete-modal-title').textContent = btn.dataset.deleteTitle || 'Silme onayı';
            $('[data-delete-text]', deleteModal).textContent = btn.dataset.deleteText || 'Bu kaydı silmek istediğinize emin misiniz?';
            deleteModal.showModal();
        }));
    }


    /* ---------- Maç penceresi ---------- */
    const matchModal = $('#match-modal');
    if (matchModal) {
        const form = $('form', matchModal);
        const field = (name) => form.elements[name];
        const scoreBox = $('[data-score-fields]', matchModal);
        let autoStadium = '';   // En son otomatik yazılan stadyum

        // Skor alanları sadece Canlı / Maç bitti durumunda görünür
        const toggleScores = () => {
            scoreBox.hidden = !['Live', 'Finished'].includes(field('Status').value);
        };
        const homeStadium = () => field('HomeTeamId').selectedOptions[0]?.dataset.stadium || '';

        // Ev sahibi değişince: stadyum boşsa ya da elle değiştirilmemişse yeni ev sahibinin stadını yaz
        field('HomeTeamId').addEventListener('change', () => {
            if (!field('Stadium').value || field('Stadium').value === autoStadium) {
                autoStadium = homeStadium();
                field('Stadium').value = autoStadium;
            }
        });
        field('Status').addEventListener('change', toggleScores);

        function openMatchModal(values, isEdit) {
            $$('.has-error', form).forEach((el) => el.classList.remove('has-error'));
            $('[data-form-alert]', form).classList.remove('is-visible');

            Object.entries(values).forEach(([name, value]) => { field(name).value = value ?? ''; });
            autoStadium = homeStadium();
            form.action = isEdit ? form.dataset.editAction : form.dataset.createAction;
            $('#match-modal-title').textContent = isEdit ? 'Maçı Düzenle' : 'Yeni Maç Ekle';
            toggleScores();
            matchModal.showModal();
        }

        $('[data-open-create]')?.addEventListener('click', () => openMatchModal({
            Id: '', Week: '', Status: 'NotStarted', HomeTeamId: '', AwayTeamId: '',
            Date: '', Time: '', Stadium: '', HomeScore: '', AwayScore: ''
        }, false));

        $$('[data-edit]').forEach((btn) => btn.addEventListener('click', () => {
            const d = btn.closest('tr').dataset;   // _MatchRow'daki data-... değerleri
            openMatchModal({
                Id: d.id, Week: d.week, Status: d.status, HomeTeamId: d.homeTeamId, AwayTeamId: d.awayTeamId,
                Date: d.date, Time: d.time, Stadium: d.stadium, HomeScore: d.homeScore, AwayScore: d.awayScore
            }, true);
        }));

        toggleScores();
    }
})();