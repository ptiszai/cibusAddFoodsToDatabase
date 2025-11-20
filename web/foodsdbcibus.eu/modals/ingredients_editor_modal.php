<div class="modal fade" id="ingredients-editor-modal" tabindex="-1" aria-labelledby="ingredientsEditorModalLabel"
    aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
    <div class="modal-dialog modal-xl">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="ingredientsEditorModalLabel">Összetevők szerkesztése</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">
                <h4 id="ingredients-product-name" class="mb-3"></h4>
                <form id="ingredients-form">
                    <input type="hidden" id="ctermekid" name="ctermekid">
                    <input type="hidden" id="delete_image_flag" name="delete_image" value="0">

                    <!-- Tab navigáció -->
                    <ul class="nav nav-tabs" id="ingredientsTab" role="tablist">
                        <li class="nav-item" role="presentation">
                            <button class="nav-link active" id="basic-data-tab" data-bs-toggle="tab"
                                data-bs-target="#basic-data" type="button" role="tab">Alapadatok</button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="nutrition-tab" data-bs-toggle="tab" data-bs-target="#nutrition"
                                type="button" role="tab">Tápérték</button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="vitamins-tab" data-bs-toggle="tab" data-bs-target="#vitamins"
                                type="button" role="tab">Vitaminok és ásványi anyagok</button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="allergens-tab" data-bs-toggle="tab" data-bs-target="#allergens"
                                type="button" role="tab">Allergének és Összetevők</button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="image-tab" data-bs-toggle="tab" data-bs-target="#image-content"
                                type="button" role="tab">Kép</button>
                        </li>
                    </ul>

                    <!-- Tab tartalom -->
                    <div class="tab-content" id="ingredientsTabContent">
                        <div class="tab-pane fade show active p-3" id="basic-data" role="tabpanel">
                            <div class="mb-3"><label for="neve" class="form-label">Megnevezés <span
                                        class="text-danger">*</span></label><input type="text" class="form-control"
                                    id="neve" name="neve" required></div>
                            <div class="mb-3"><label for="neveShort" class="form-label">Rövid neve</label><input
                                    type="text" class="form-control" id="neveShort" name="neveShort"></div>
                            <div class="row">
                                <div class="col-md-6 mb-3"><label for="mennyiseg"
                                        class="form-label">Mennyiség</label><input type="text" class="form-control"
                                        id="mennyiseg" name="mennyiseg"></div>
                                <div class="col-md-6 mb-3"><label for="cegysegekid"
                                        class="form-label">Egység</label><select class="form-select" id="cegysegekid"
                                        name="cegysegekid"></select></div>
                            </div>
                            <div class="mb-3"><label for="cforgalmazoid" class="form-label">Forgalmazó</label><select
                                    class="form-select" id="cforgalmazoid" name="cforgalmazoid"></select></div>
                            <div class="mb-3"><label for="cgyartoid" class="form-label">Gyártó</label><select
                                    class="form-select" id="cgyartoid" name="cgyartoid"></select></div>
                            <div class="mb-3"><label for="ckategoriaid" class="form-label">Kategória</label><select
                                    class="form-select" id="ckategoriaid" name="ckategoriaid"></select></div>
                            <div class="mb-3"><label for="forraslink" class="form-label">Forrás URL</label><input
                                    type="text" class="form-control" id="forraslink" name="forraslink"></div>
                        </div>

                        <!-- Tápérték -->
                        <div class="tab-pane fade p-3" id="nutrition" role="tabpanel">
                            <div class="row">
                                <div class="col-md-6">
                                    <h5>Tápérték</h5>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="osszetevokbazis">Egység (100g/100ml): <span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control"
                                                name="osszetevokbazis" id="osszetevokbazis"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="energia_kJ">Energia kJ:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="energia_kJ"
                                                id="energia_kJ"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="energia_kcal">Energia kcal:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="energia_kcal"
                                                id="energia_kcal"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="zsir_g">Zsír g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="zsir_g"
                                                id="zsir_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="telitett_zsirsav_g">- telített zsírsav g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control"
                                                name="telitett_zsirsav_g" id="telitett_zsirsav_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="szenhidrat_g">Szénhidrát g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="szenhidrat_g"
                                                id="szenhidrat_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="cukrok_g">- cukrok g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="cukrok_g"
                                                id="cukrok_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="feherje_g">Fehérje g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="feherje_g"
                                                id="feherje_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="so_g">Só g:<span class="text-danger">*</span></label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="so_g"
                                                id="so_g"></div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <h5>Egyéb (nem kötelező)</h5>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="egyszeresen_telitetlen_zsirsav_g">- egyszeresen
                                                telítetlen zsírsav g:</label></div>
                                        <div class="col-6"><input type="text" class="form-control"
                                                name="egyszeresen_telitetlen_zsirsav_g"
                                                id="egyszeresen_telitetlen_zsirsav_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="tobbszorosen_telitetlen_zsirsav_g">- többszörösen
                                                telítetlen zsírsav g:</label></div>
                                        <div class="col-6"><input type="text" class="form-control"
                                                name="tobbszorosen_telitetlen_zsirsav_g"
                                                id="tobbszorosen_telitetlen_zsirsav_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="poliolok_g">- poliolok g:</label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="poliolok_g"
                                                id="poliolok_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="kemenyíto_g">- keményítő g:</label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="kemenyíto_g"
                                                id="kemenyíto_g"></div>
                                    </div>
                                    <div class="row align-items-center mb-2">
                                        <div class="col-6"><label for="rost_g">rost g:</label></div>
                                        <div class="col-6"><input type="text" class="form-control" name="rost_g"
                                                id="rost_g"></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- Vitaminok -->
                        <div class="tab-pane fade p-3" id="vitamins" role="tabpanel">
                            <div class="row">
                                <div class="col-md-4"><label>A-vitamin µg:</label><input type="text"
                                        class="form-control" name="A_vitamin_μg"></div>
                                <div class="col-md-4"><label>D-vitamin µg:</label><input type="text"
                                        class="form-control" name="D_vitamin_μg"></div>
                                <div class="col-md-4"><label>E-vitamin mg:</label><input type="text"
                                        class="form-control" name="E_vitamin_mg"></div>
                                <div class="col-md-4"><label>K-vitamin µg:</label><input type="text"
                                        class="form-control" name="K_vitamin_μg"></div>
                                <div class="col-md-4"><label>C-vitamin mg:</label><input type="text"
                                        class="form-control" name="C_vitamin_mg"></div>
                                <div class="col-md-4"><label>Tiamin mg:</label><input type="text" class="form-control"
                                        name="Tiamin_mg"></div>
                                <div class="col-md-4"><label>Riboflavin mg:</label><input type="text"
                                        class="form-control" name="Riboflavin_mg"></div>
                                <div class="col-md-4"><label>Niacin mg:</label><input type="text" class="form-control"
                                        name="Niacin_mg"></div>
                                <div class="col-md-4"><label>B6-vitamin mg:</label><input type="text"
                                        class="form-control" name="B6_vitamin_mg"></div>
                                <div class="col-md-4"><label>Folsav µg:</label><input type="text" class="form-control"
                                        name="Folsav_μg"></div>
                                <div class="col-md-4"><label>B12-vitamin µg:</label><input type="text"
                                        class="form-control" name="B12_vitamin_μg"></div>
                                <div class="col-md-4"><label>Biotin µg:</label><input type="text" class="form-control"
                                        name="Biotin_μg"></div>
                                <div class="col-md-4"><label>Pantoténsav mg:</label><input type="text"
                                        class="form-control" name="Pantotensav_mg"></div>
                                <div class="col-md-4"><label>Kálium mg:</label><input type="text" class="form-control"
                                        name="Kalium_mg"></div>
                                <div class="col-md-4"><label>Klorid mg:</label><input type="text" class="form-control"
                                        name="Klorid_mg"></div>
                                <div class="col-md-4"><label>Kalcium mg:</label><input type="text" class="form-control"
                                        name="Kalcium_mg"></div>
                                <div class="col-md-4"><label>Foszfor mg:</label><input type="text" class="form-control"
                                        name="Foszfor_mg"></div>
                                <div class="col-md-4"><label>Magnézium mg:</label><input type="text"
                                        class="form-control" name="Magnezium_mg"></div>
                                <div class="col-md-4"><label>Vas mg:</label><input type="text" class="form-control"
                                        name="Vas_mg"></div>
                                <div class="col-md-4"><label>Cink mg:</label><input type="text" class="form-control"
                                        name="Cink_mg"></div>
                                <div class="col-md-4"><label>Réz mg:</label><input type="text" class="form-control"
                                        name="Rez_mg"></div>
                                <div class="col-md-4"><label>Mangán mg:</label><input type="text" class="form-control"
                                        name="Mangan_mg"></div>
                                <div class="col-md-4"><label>Fluor mg:</label><input type="text" class="form-control"
                                        name="Fluor_mg"></div>
                                <div class="col-md-4"><label>Szelén µg:</label><input type="text" class="form-control"
                                        name="Szelen_μg"></div>
                                <div class="col-md-4"><label>Króm µg:</label><input type="text" class="form-control"
                                        name="Krom_μg"></div>
                                <div class="col-md-4"><label>Molibdén µg:</label><input type="text" class="form-control"
                                        name="Molibden_μg"></div>
                                <div class="col-md-4"><label>Jód µg:</label><input type="text" class="form-control"
                                        name="Jod_μg"></div>
                            </div>
                        </div>
                        <!-- Allergének -->
                        <div class="tab-pane fade p-3" id="allergens" role="tabpanel">
                            <div class="row">
                                <div class="col-md-6">
                                    <h5 class="d-flex align-items-center">
                                        Allergének
                                        <span id="open-allergen-info" class="ms-2" style="cursor: pointer;" title="Allergén útmutató">
                                            <i class="bi bi-info-circle-fill text-primary"></i>
                                        </span>
                                    </h5>
                                    <div class="allergen-grid">
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="1" id="allerg-1"><label class="form-check-label"
                                                for="allerg-1">Nincs</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="2" id="allerg-2"><label class="form-check-label"
                                                for="allerg-2">Glutént tartalmazó gabonafélék</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="3" id="allerg-3"><label class="form-check-label"
                                                for="allerg-3">Rákfélék és a belőlük készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="4" id="allerg-4"><label class="form-check-label"
                                                for="allerg-4">Tojás és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="5" id="allerg-5"><label class="form-check-label"
                                                for="allerg-5">Hal és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="6" id="allerg-6"><label class="form-check-label"
                                                for="allerg-6">Földimogyoró és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="7" id="allerg-7"><label class="form-check-label"
                                                for="allerg-7">Szójabab és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="8" id="allerg-8"><label class="form-check-label"
                                                for="allerg-8">Tej és az abból készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="9" id="allerg-9"><label class="form-check-label"
                                                for="allerg-9">Diófélék</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="10" id="allerg-10"><label class="form-check-label"
                                                for="allerg-10">Zeller és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="11" id="allerg-11"><label class="form-check-label"
                                                for="allerg-11">Mustár és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="12" id="allerg-12"><label class="form-check-label"
                                                for="allerg-12">Szezámmag és a belőle készült termékek.</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="13" id="allerg-13"><label class="form-check-label"
                                                for="allerg-13">Kén-dioxid és az SO2-ben kifejezett szulfitok</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="14" id="allerg-14"><label class="form-check-label"
                                                for="allerg-14">Csillagfürt és a belőle készült termékek</label></div>
                                        <div class="form-check"><input class="form-check-input" type="checkbox"
                                                value="15" id="allerg-15"><label class="form-check-label"
                                                for="allerg-15">Puhatestűek és a belőlük készült termékek</label></div>
                                    </div>
                                    <style>
                                        .allergen-grid {
                                            display: grid;
                                            grid-template-columns: repeat(2, 1fr);
                                            gap: 0.5rem;
                                        }
                                    </style>
                                </div>
                                <div class="col-md-6">
                                    <h5>Összetevők szövegesen</h5>
                                    <textarea class="form-control" name="osszetevoktext" id="osszetevoktext"
                                        rows="10"></textarea>
                                </div>
                            </div>
                        </div>

                        <!-- Kép Feltöltés -->
                        <div class="tab-pane fade p-3" id="image-content" role="tabpanel">
                            <div class="row">
                                <div class="col-md-6">
                                    <h5>Kép feltöltése</h5>
                                    <p>Válasszon képet a termékhez.</p>
                                    <div class="mb-3">
                                        <label for="product_image_input" class="form-label">Képfájl kiválasztása (JPG, PNG)</label>
                                        <input class="form-control" type="file" id="product_image_input" name="product_image" accept="image/jpeg, image/png">
                                    </div>
                                    <button type="button" id="remove-image-btn" class="btn btn-danger mt-3">Jelenlegi kép törlése</button>
                                </div>
                                <div class="col-md-6 text-center">
                                    <h5>Előnézet</h5>
                                    <img id="image-preview" src="https://via.placeholder.com/400" class="img-fluid rounded" alt="Kép előnézet">
                                    <small id="image-info-text" class="form-text text-muted d-block mt-2">Jelenleg nincs kép feltöltve.</small>
                                </div>
                            </div>
                        </div>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <div id="product-editor-error-alert" class="alert alert-danger p-2 me-auto d-none" role="alert"></div>

                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kilép</button>
                <button type="submit" form="ingredients-form" class="btn btn-primary">Mentés</button>
            </div>
        </div>
    </div>
</div>