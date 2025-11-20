<div class="modal fade" id="distributor-modal" tabindex="-1" aria-labelledby="distributorModalLabel" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="distributorModalLabel">Forgalmazó hozzáadása</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                <form id="distributor-form">
                    <input type="hidden" id="distributor_id" name="distributor_id">

                    <div class="mb-3">
                        <label for="fornev" class="form-label">Név <span class="text-danger">*</span></label>
                        <input type="text" class="form-control" id="fornev" name="fornev" required>
                    </div>
                    <div class="mb-3">
                        <label for="forshortname" class="form-label">Rövid Név</label>
                        <input type="text" class="form-control" id="forshortname" name="forshortname">
                    </div>
                    <div class="mb-3">
                        <label for="forcim" class="form-label">Cím</label>
                        <input type="text" class="form-control" id="forcim" name="forcim">
                    </div>
                    <div class="mb-3">
                        <label for="forURL" class="form-label">URL</label>
                        <input type="url" class="form-control" id="forURL" name="forURL"
                            placeholder="https://example.com">
                    </div>
                    <div class="mb-3">
                        <label for="foradoszam" class="form-label">Adószám</label>
                        <input type="text" class="form-control" id="foradoszam" name="foradoszam">
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kilép</button>
                <button type="submit" form="distributor-form" class="btn btn-primary">Mentés</button>
            </div>
        </div>
    </div>
</div>