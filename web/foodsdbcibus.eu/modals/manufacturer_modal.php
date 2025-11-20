<div class="modal fade" id="manufacturer-modal" tabindex="-1" aria-labelledby="manufacturerModalLabel"
    aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="manufacturerModalLabel">Gyártó hozzáadása</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                <form id="manufacturer-form">
                    <input type="hidden" id="manufacturer_id" name="manufacturer_id">
                    <div class="mb-3">
                        <label for="gyarnev" class="form-label">Név <span class="text-danger">*</span></label>
                        <input type="text" class="form-control" id="gyarnev" name="gyarnev" required>
                    </div>
                    <div class="mb-3">
                        <label for="gyarcim" class="form-label">Cím</label>
                        <input type="text" class="form-control" id="gyarcim" name="gyarcim">
                    </div>
                    <div class="mb-3">
                        <label for="gyarURL" class="form-label">URL</label>
                        <input type="url" class="form-control" id="gyarURL" name="gyarURL"
                            placeholder="https://example.com">
                    </div>
                    <div class="mb-3">
                        <label for="gyaradoszam" class="form-label">Adószám</label>
                        <input type="text" class="form-control" id="gyaradoszam" name="gyaradoszam">
                    </div>
                    <div class="mb-3">
                        <label for="gyarengedelyszam" class="form-label">Engedélyszám</label>
                        <input type="text" class="form-control" id="gyarengedelyszam" name="gyarengedelyszam">
                    </div>
                    <div class="mb-3">
                        <label for="gyarFELIR" class="form-label">FELIR szám</label>
                        <input type="text" class="form-control" id="gyarFELIR" name="gyarFELIR">
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kilép</button>
                <button type="submit" form="manufacturer-form" class="btn btn-primary">Mentés</button>
            </div>
        </div>
    </div>
</div>